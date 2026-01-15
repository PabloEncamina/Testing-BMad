using Moq;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using NbaCardGame.Server.Data.NbaPlayerData;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Shared.Models;
using Azure;
using Microsoft.Extensions.Logging;
using Xunit;

namespace NbaCardGame.Tests.Features.Game;

public class GameServiceStealTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockPlayersSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _gameService;

    public GameServiceStealTests()
    {
        _mockTableStorage = new Mock<ITableStorageClient>();
        _mockPlayersSeeder = new Mock<INbaPlayersSeeder>();
        _mockCardDeck = new Mock<ICardDeckService>();
        _mockLogger = new Mock<ILogger<GameService>>();
        
        _gameService = new GameService(
            _mockTableStorage.Object,
            _mockPlayersSeeder.Object,
            _mockCardDeck.Object,
            null,
            _mockLogger.Object);
    }

    [Fact]
    public async Task StealCardAsync_SwapsCardsWithNextPlayer()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        var player1 = gameState.Players[0];
        var player2 = gameState.Players[1];
        var originalCard1 = player1.Cards[0];
        var originalCard2 = player2.Cards[0];
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.StealCardAsync("TEST-1234", player1.Name);

        // Assert
        Assert.Equal(originalCard2.Name, result.Players[0].Cards[0].Name);
        Assert.Equal(originalCard1.Name, result.Players[1].Cards[0].Name);
    }

    [Fact]
    public async Task StealCardAsync_AdvancesToNextPlayer()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.StealCardAsync("TEST-1234", gameState.Players[0].Name);

        // Assert
        Assert.Equal(1, result.CurrentPlayerIndex);
    }

    [Fact]
    public async Task StealCardAsync_TransitionsToFinalDraw_WhenAllPlayersStole()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        gameState.CurrentPlayerIndex = 1;
        gameState.Players[0].IsReady = true;
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.StealCardAsync("TEST-1234", gameState.Players[1].Name);

        // Assert
        Assert.Equal(GamePhase.FinalDraw, result.CurrentPhase);
        Assert.False(result.Players[0].IsReady);
        Assert.False(result.Players[1].IsReady);
    }

    [Fact]
    public async Task StealCardAsync_ThrowsException_WhenNotStealPhase()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.CardChanges;
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.StealCardAsync("TEST-1234", gameState.Players[0].Name));
        Assert.Contains("Steal action is only allowed in Phase 2", ex.Message);
    }

    [Fact]
    public async Task StealCardAsync_ThrowsException_WhenNotPlayerTurn()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        gameState.CurrentPlayerIndex = 0;
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.StealCardAsync("TEST-1234", gameState.Players[1].Name));
        Assert.Contains("It's not your turn", ex.Message);
    }

    [Fact]
    public async Task StealCardAsync_PersistsToAzure()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        await _gameService.StealCardAsync("TEST-1234", gameState.Players[0].Name);

        // Assert
        _mockTableStorage.Verify(ts => ts.UpsertEntityAsync(
            "GameStates",
            It.IsAny<GameStateEntity>(),
            Azure.Data.Tables.TableUpdateMode.Replace), Times.Once);
    }

    [Fact]
    public async Task StealCardAsync_MarksPlayerAsReady()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.StealCardAsync("TEST-1234", gameState.Players[0].Name);

        // Assert
        Assert.True(result.Players[0].IsReady);
    }

    private void MockGetGameState(GameState gameState)
    {
        var entity = GameStateEntity.FromGameState(gameState);
        _mockTableStorage.Setup(ts => ts.GetEntityAsync<GameStateEntity>(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(entity);
    }

    private void MockUpsertEntityAsync()
    {
        _mockTableStorage.Setup(ts => ts.UpsertEntityAsync(
            It.IsAny<string>(), It.IsAny<GameStateEntity>(), It.IsAny<Azure.Data.Tables.TableUpdateMode>()))
            .ReturnsAsync(Mock.Of<Response>());
    }

    private GameState CreateTestGameState()
    {
        var player1 = new PlayerState
        {
            Name = "Player1",
            Cards = new List<NbaCard>
            {
                new NbaCard
                {
                    Name = "LeBron James",
                    PhotoUrl = string.Empty,
                    PPG = 25.4,
                    RPG = 7.9,
                    APG = 7.2,
                    SPG = 1.3,
                    ThreePM = 2.1,
                    FGPercent = 52.4
                }
            },
            RemainingChanges = 0,
            IsReady = false,
            IsActive = true,
            TurnOrder = 0
        };

        var player2 = new PlayerState
        {
            Name = "Player2",
            Cards = new List<NbaCard>
            {
                new NbaCard
                {
                    Name = "Stephen Curry",
                    PhotoUrl = string.Empty,
                    PPG = 29.1,
                    RPG = 5.5,
                    APG = 6.3,
                    SPG = 1.6,
                    ThreePM = 4.8,
                    FGPercent = 48.2
                }
            },
            RemainingChanges = 0,
            IsReady = false,
            IsActive = true,
            TurnOrder = 1
        };

        return new GameState
        {
            RoomCode = "TEST-1234",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            Players = new List<PlayerState> { player1, player2 },
            DeckRemaining = new List<NbaCard>(),
            LastActivity = DateTime.UtcNow,
            IsCompleted = false
        };
    }
}
