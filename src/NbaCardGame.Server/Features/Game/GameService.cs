using Microsoft.AspNetCore.SignalR;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using NbaCardGame.Server.Data.NbaPlayerData;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Features.Rooms;
using NbaCardGame.Server.Features.Rooms.Models;
using NbaCardGame.Server.Shared.Models;

namespace NbaCardGame.Server.Features.Game;

public interface IGameService
{
    Task<GameState> InitializeGameAsync(string roomCode, Room room, string requestingPlayerName);
    Task<GameState?> GetGameStateAsync(string roomCode);
    Task<GameState> DrawCardAsync(string roomCode, string playerName);
    Task<GameState> ChangeCardAsync(string roomCode, string playerName);
    Task<GameState> KeepCardAsync(string roomCode, string playerName);
    Task<GameState> StealCardAsync(string roomCode, string playerName);
    Task<GameState> FinalDrawCardAsync(string roomCode, string playerName);
    Task<GameState> AdvancePhaseAsync(string roomCode);
}

public class GameService : IGameService
{
    private readonly ITableStorageClient _tableStorageClient;
    private readonly INbaPlayersSeeder _playersSeeder;
    private readonly ICardDeckService _cardDeckService;
    private readonly IGameEngine _gameEngine;
    private readonly IHubContext<RoomHub>? _hubContext;
    private readonly ILogger<GameService> _logger;
    private const string GameStatesTable = "GameStates";
    private static readonly Random _random = new();

    public GameService(
        ITableStorageClient tableStorageClient, 
        INbaPlayersSeeder playersSeeder,
        ICardDeckService cardDeckService,
        IHubContext<RoomHub>? hubContext,
        ILogger<GameService> logger)
    {
        _tableStorageClient = tableStorageClient;
        _playersSeeder = playersSeeder;
        _cardDeckService = cardDeckService;
        _gameEngine = new GameEngine();
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<GameState> InitializeGameAsync(string roomCode, Room room, string requestingPlayerName)
    {
        // Authorization: Only room creator can start the game
        if (!room.CreatorName.Equals(requestingPlayerName, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException($"Only the room creator ({room.CreatorName}) can start the game");
        }

        var allPlayers = _playersSeeder.GetAllPlayers();
        var shuffledDeck = _cardDeckService.ShuffleDeck(allPlayers.ToList());
        var turnOrder = Enumerable.Range(0, room.PlayerNames.Count).OrderBy(_ => _random.Next()).ToList();
        
        var gameState = new GameState
        {
            RoomCode = roomCode,
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = room.SelectedStat.ToString(),
            DeckRemaining = shuffledDeck,
            Players = room.PlayerNames.Select((name, index) => new PlayerState
            {
                Name = name,
                Cards = new List<NbaCard> { _cardDeckService.DrawCard(shuffledDeck) },
                RemainingChanges = 3,
                IsReady = false,
                IsActive = true,
                TurnOrder = turnOrder[index]
            }).OrderBy(p => p.TurnOrder).ToList(),
            LastActivity = DateTime.UtcNow,
            IsCompleted = false
        };

        var entity = GameStateEntity.FromGameState(gameState);
        await _tableStorageClient.UpsertEntityAsync(GameStatesTable, entity);
        
        _logger.LogInformation("Game initialized for room {RoomCode} with {PlayerCount} players", roomCode, gameState.Players.Count);
        
        // Notify via SignalR
        if (_hubContext != null)
        {
            await _hubContext.Clients.Group($"Room_{roomCode}_All").SendAsync("GameStateUpdated", gameState);
        }
        
        return gameState;
    }

    public async Task<GameState?> GetGameStateAsync(string roomCode)
    {
        try
        {
            var entity = await _tableStorageClient.GetEntityAsync<GameStateEntity>(GameStatesTable, "GameState", roomCode);
            return entity?.ToGameState();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve game state for room {RoomCode}", roomCode);
            return null;
        }
    }

    public async Task<GameState> DrawCardAsync(string roomCode, string playerName)
    {
        try
        {
            var gameState = await GetGameStateAsync(roomCode);
            if (gameState == null) throw new InvalidOperationException($"Game not found for room {roomCode}");

            var player = gameState.Players.FirstOrDefault(p => p.Name == playerName);
            if (player == null) throw new InvalidOperationException($"Player {playerName} not found");
            if (player.RemainingChanges <= 0) throw new InvalidOperationException("No remaining card changes");

            var newCard = _cardDeckService.DrawCard(gameState.DeckRemaining);
            player.Cards.Clear();
            player.Cards.Add(newCard);
            player.RemainingChanges--;
            await SaveGameStateAsync(gameState);
            _logger.LogInformation("Player {PlayerName} drew new card in room {RoomCode}", playerName, roomCode);
            
            return gameState;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Draw card failed for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw;
        }
        catch (Azure.RequestFailedException)
        {
            // Let Azure exceptions propagate for retry logic
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DrawCardAsync for {RoomCode}", roomCode);
            throw new InvalidOperationException("An error occurred while drawing card", ex);
        }
    }

    public async Task<GameState> ChangeCardAsync(string roomCode, string playerName)
    {
        try
        {
            var gameState = await GetGameStateAsync(roomCode);
            if (gameState == null) throw new InvalidOperationException($"Game not found for room {roomCode}");

            // Validate phase
            if (gameState.CurrentPhase != GamePhase.CardChanges)
                throw new InvalidOperationException("Card changes are only allowed in Phase 1 (CardChanges phase)");

            var player = gameState.Players.FirstOrDefault(p => p.Name == playerName);
            if (player == null) throw new InvalidOperationException($"Player {playerName} not found");

            // Validate it's player's turn
            var currentPlayer = gameState.CurrentPlayer;
            if (currentPlayer?.Name != playerName)
                throw new InvalidOperationException("It's not your turn");

            // Validate remaining changes
            if (player.RemainingChanges <= 0) 
                throw new InvalidOperationException("No remaining card changes");

            // Return old card to bottom of deck
            if (player.Cards.Count > 0)
            {
                var oldCard = player.Cards[0];
                gameState.DeckRemaining.Add(oldCard);
            }

            // Draw new card from deck
            var newCard = _cardDeckService.DrawCard(gameState.DeckRemaining);
            player.Cards.Clear();
            player.Cards.Add(newCard);

            // Decrement remaining changes
            player.RemainingChanges--;
            player.IsReady = player.RemainingChanges == 0;
            
            await SaveGameStateAsync(gameState);
            _logger.LogInformation("Player {PlayerName} changed card successfully ({Remaining} changes left) in {RoomCode}", 
                playerName, player.RemainingChanges, roomCode);
            
            return gameState;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Card change failed for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw;
        }
        catch (Azure.RequestFailedException)
        {
            // Let Azure exceptions propagate for retry logic
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in ChangeCardAsync for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw new InvalidOperationException("An error occurred while changing card", ex);
        }
    }

    public async Task<GameState> KeepCardAsync(string roomCode, string playerName)
    {
        try
        {
            var gameState = await GetGameStateAsync(roomCode);
            if (gameState == null) throw new InvalidOperationException($"Game not found for room {roomCode}");

            // Validate phase
            if (gameState.CurrentPhase != GamePhase.CardChanges)
                throw new InvalidOperationException("Keep card is only allowed in Phase 1 (CardChanges phase)");

            var player = gameState.Players.FirstOrDefault(p => p.Name == playerName);
            if (player == null) throw new InvalidOperationException($"Player {playerName} not found");

            // Validate it's player's turn
            var currentPlayer = gameState.CurrentPlayer;
            if (currentPlayer?.Name != playerName)
                throw new InvalidOperationException("It's not your turn");

            // Set remaining changes to 0 and mark as ready
            player.RemainingChanges = 0;
            player.IsReady = true;

            // Advance to next player
            gameState.AdvanceToNextPlayer();

            // Check if all players are ready (RemainingChanges = 0)
            var allReady = gameState.Players.All(p => p.RemainingChanges == 0);
            if (allReady)
            {
                // Transition to Steal phase
                gameState.AdvancePhase();
                _logger.LogInformation("All players ready, advancing to {Phase} in {RoomCode}", 
                    gameState.CurrentPhase, roomCode);
            }
            
            await SaveGameStateAsync(gameState);
            _logger.LogInformation("Player {PlayerName} kept card in room {RoomCode}", playerName, roomCode);
            
            return gameState;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Keep card failed for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw;
        }
        catch (Azure.RequestFailedException)
        {
            // Let Azure exceptions propagate for retry logic
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in KeepCardAsync for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw new InvalidOperationException("An error occurred while keeping card", ex);
        }
    }

    public async Task<GameState> AdvancePhaseAsync(string roomCode)
    {
        var gameState = await GetGameStateAsync(roomCode);
        if (gameState == null) throw new InvalidOperationException($"Game not found for room {roomCode}");

        gameState.AdvancePhase();
        
        await SaveGameStateAsync(gameState);
        _logger.LogInformation("Game {RoomCode} advanced to phase {Phase}", roomCode, gameState.CurrentPhase);
        
        return gameState;
    }

    public async Task<GameState> StealCardAsync(string roomCode, string playerName)
    {
        try
        {
            var gameState = await GetGameStateAsync(roomCode);
            if (gameState == null) throw new InvalidOperationException($"Game not found for room {roomCode}");

            // Validate phase
            if (gameState.CurrentPhase != GamePhase.Steal)
                throw new InvalidOperationException("Steal action is only allowed in Phase 2 (Steal phase)");

            var player = gameState.Players.FirstOrDefault(p => p.Name == playerName);
            if (player == null) throw new InvalidOperationException($"Player {playerName} not found");

            // Validate it's player's turn
            var currentPlayer = gameState.CurrentPlayer;
            if (currentPlayer?.Name != playerName)
                throw new InvalidOperationException("It's not your turn");

            // Find next player in turn order
            var currentIndex = gameState.Players.IndexOf(player);
            var nextPlayerIndex = (currentIndex + 1) % gameState.Players.Count;
            var targetPlayer = gameState.Players[nextPlayerIndex];

            // Validate both players have cards
            if (player.Cards.Count == 0 || targetPlayer.Cards.Count == 0)
                throw new InvalidOperationException("Cannot steal: one or both players have no cards");

            // Swap cards atomically
            var tempCard = player.Cards[0];
            player.Cards[0] = targetPlayer.Cards[0];
            targetPlayer.Cards[0] = tempCard;

            // Mark as ready
            player.IsReady = true;

            // Advance to next player
            gameState.AdvanceToNextPlayer();

            // Check if all players are ready (completed their steal turn)
            var allReady = gameState.Players.All(p => p.IsReady);
            if (allReady)
            {
                // Transition to FinalDraw phase
                gameState.AdvancePhase();
                // Reset IsReady for next phase
                foreach (var p in gameState.Players)
                {
                    p.IsReady = false;
                }
                _logger.LogInformation("All players completed steal phase, advancing to {Phase} in {RoomCode}", 
                    gameState.CurrentPhase, roomCode);
            }
            
            await SaveGameStateAsync(gameState);
            _logger.LogInformation("Player {PlayerName} stole card from {TargetName} in room {RoomCode}", 
                playerName, targetPlayer.Name, roomCode);
            
            return gameState;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Steal card failed for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw;
        }
        catch (Azure.RequestFailedException)
        {
            // Let Azure exceptions propagate for retry logic
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in StealCardAsync for {PlayerName} in {RoomCode}", playerName, roomCode);
            throw new InvalidOperationException("An error occurred while stealing card", ex);
        }
    }

    private async Task SaveGameStateAsync(GameState gameState)
    {
        // Update LastActivity timestamp
        gameState.LastActivity = DateTime.UtcNow;
        
        var entity = GameStateEntity.FromGameState(gameState);
        
        // Retry logic for ETag conflicts (optimistic concurrency)
        int maxRetries = 3;
        int retryCount = 0;
        Exception? lastException = null;
        
        while (retryCount < maxRetries)
        {
            try
            {
                await _tableStorageClient.UpsertEntityAsync(GameStatesTable, entity, Azure.Data.Tables.TableUpdateMode.Replace);
                
                // Log successful persistence
                _logger.LogInformation("Game state persisted for room {RoomCode}", gameState.RoomCode);
                
                // Notify via SignalR
                if (_hubContext != null)
                {
                    await _hubContext.Clients.Group($"Room_{gameState.RoomCode}_All").SendAsync("ReceiveGameStateUpdate", gameState);
                }
                
                return; // Success, exit
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 412) // ETag conflict
            {
                lastException = ex;
                retryCount++;
                _logger.LogWarning("ETag conflict while saving game state for room {RoomCode}, retry {RetryCount}/{MaxRetries}", 
                    gameState.RoomCode, retryCount, maxRetries);
                
                if (retryCount < maxRetries)
                {
                    // Brief delay before retry to reduce contention
                    await Task.Delay(50);
                }
            }
        }
        
        // All retries exhausted
        _logger.LogError(lastException, "Failed to save game state for room {RoomCode} after {MaxRetries} attempts", 
            gameState.RoomCode, maxRetries);
        throw lastException ?? new InvalidOperationException("Failed to save game state after retries");
    }

    public async Task<GameState> FinalDrawCardAsync(string roomCode, string playerName)
    {
        // Retrieve current GameState
        var entity = await _tableStorageClient.GetEntityAsync<GameStateEntity>(GameStatesTable, roomCode, roomCode);
        var gameState = entity.ToGameState();
        
        // Validate phase
        if (gameState.CurrentPhase != GamePhase.FinalDraw)
        {
            throw new InvalidOperationException("Final draw is only allowed in Phase 3 (Final Draw)");
        }
        
        // Validate that player is the last player in turn order
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).FirstOrDefault();
        if (lastPlayer?.Name != playerName)
        {
            throw new InvalidOperationException("Only the last player in turn order can draw the final card");
        }
        
        // Validate that player hasn't already drawn
        if (lastPlayer.Cards.Count > 1)
        {
            throw new InvalidOperationException("Final card has already been drawn");
        }
        
        // Validate deck has cards
        if (gameState.DeckRemaining.Count == 0)
        {
            throw new InvalidOperationException("No cards remaining in deck");
        }
        
        try
        {
            // Draw a new card from deck
            var newCard = _cardDeckService.DrawCard(gameState.DeckRemaining);
            
            // Add the bonus card to the player's cards list
            lastPlayer.Cards.Add(newCard);
            
            // Mark player as ready (final action complete)
            lastPlayer.IsReady = true;
            
            // Calculate final results (winner and eliminated player)
            gameState = _gameEngine.CalculateFinalResults(gameState);
            
            // Persist updated game state
            await SaveGameStateAsync(gameState);
            
            _logger.LogInformation("Player {PlayerName} drew final bonus card: {CardName} in room {RoomCode}. Winner: {Winner}, Eliminated: {Eliminated}", 
                playerName, newCard.Name, roomCode, gameState.WinnerName, gameState.EliminatedPlayerName);
            
            return gameState;
        }
        catch (Azure.RequestFailedException ex)
        {
            _logger.LogError(ex, "Azure error during final draw for player {PlayerName} in room {RoomCode}", 
                playerName, roomCode);
            throw;
        }
    }

    private NbaCard GetRandomCard(IReadOnlyList<NbaCard> allPlayers)
    {
        return allPlayers[_random.Next(allPlayers.Count)];
    }
}
