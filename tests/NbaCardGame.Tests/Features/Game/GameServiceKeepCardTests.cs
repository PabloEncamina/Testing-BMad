using Moq;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using NbaCardGame.Server.Data.NbaPlayerData;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Shared.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.Extensions.Logging;
using Xunit;

namespace NbaCardGame.Tests.Features.Game;

public class GameServiceKeepCardTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockPlayersSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _gameService;

    public GameServiceKeepCardTests()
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
    public async Task KeepCardAsync_ValidTurn_SetsRemainingChangesToZero()
    {
        // Arrange
        var gameState = CreateTestGameState();
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.KeepCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Equal(0, result.Players[0].RemainingChanges);
        Assert.True(result.Players[0].IsReady);
    }

    [Fact]
    public async Task KeepCardAsync_ValidTurn_AdvancesToNextPlayer()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var initialPlayerIndex = gameState.CurrentPlayerIndex;
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.KeepCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Equal(initialPlayerIndex + 1, result.CurrentPlayerIndex);
    }

    [Fact]
    public async Task KeepCardAsync_LastPlayer_WrapsAroundToFirstPlayer()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPlayerIndex = 1; // Bob (last player)
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.KeepCardAsync(gameState.RoomCode, "Bob");

        // Assert
        Assert.Equal(0, result.CurrentPlayerIndex);
    }

    [Fact]
    public async Task KeepCardAsync_AllPlayersReady_TransitionsToStealPhase()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[1].RemainingChanges = 0; // Bob already ready
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.KeepCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Equal(GamePhase.Steal, result.CurrentPhase);
    }

    [Fact]
    public async Task KeepCardAsync_NotAllReady_StaysInCardChangesPhase()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[1].RemainingChanges = 2; // Bob still has changes
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        var result = await _gameService.KeepCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Equal(GamePhase.CardChanges, result.CurrentPhase);
    }

    [Fact]
    public async Task KeepCardAsync_NotPlayerTurn_ThrowsInvalidOperationException()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPlayerIndex = 1; // Bob's turn
        MockGetGameState(gameState);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.KeepCardAsync(gameState.RoomCode, "Alice"));
        
        Assert.Contains("not your turn", exception.Message.ToLower());
    }

    [Fact]
    public async Task KeepCardAsync_WrongPhase_ThrowsInvalidOperationException()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        MockGetGameState(gameState);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.KeepCardAsync(gameState.RoomCode, "Alice"));
        
        Assert.Contains("phase", exception.Message.ToLower());
    }

    [Fact]
    public async Task KeepCardAsync_ValidAction_PersistsGameState()
    {
        // Arrange
        var gameState = CreateTestGameState();
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        // Act
        await _gameService.KeepCardAsync(gameState.RoomCode, "Alice");

        // Assert
        _mockTableStorage.Verify(
            t => t.UpsertEntityAsync(
                It.IsAny<string>(),
                It.IsAny<ITableEntity>(),
                TableUpdateMode.Replace),
            Times.AtLeastOnce);
    }

    private GameState CreateTestGameState()
    {
        return new GameState
        {
            RoomCode = "TEST-KEEP",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            DeckRemaining = new List<NbaCard>(),
            Players = new List<PlayerState>
            {
                new PlayerState 
                { 
                    Name = "Alice", 
                    IsActive = true, 
                    RemainingChanges = 2,
                    Cards = new List<NbaCard> 
                    { 
                        new NbaCard { Name = "LeBron James", PPG = 27.2 } 
                    }
                },
                new PlayerState 
                { 
                    Name = "Bob", 
                    IsActive = true, 
                    RemainingChanges = 3,
                    Cards = new List<NbaCard> 
                    { 
                        new NbaCard { Name = "Stephen Curry", PPG = 32.0 } 
                    }
                }
            },
            LastActivity = DateTime.UtcNow
        };
    }

    private void MockGetGameState(GameState gameState)
    {
        var entity = GameStateEntity.FromGameState(gameState);
        _mockTableStorage
            .Setup(t => t.GetEntityAsync<GameStateEntity>(
                "GameStates",
                "GameState",
                gameState.RoomCode
            ))
            .ReturnsAsync(entity);
    }

    private void MockUpsertEntityAsync()
    {
        _mockTableStorage
            .Setup(t => t.UpsertEntityAsync(
                It.IsAny<string>(),
                It.IsAny<ITableEntity>(),
                TableUpdateMode.Replace
            ))
            .ReturnsAsync(Mock.Of<Response>());
    }
}
