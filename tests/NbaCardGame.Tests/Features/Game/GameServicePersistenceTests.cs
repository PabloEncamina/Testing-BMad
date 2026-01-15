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

public class GameServicePersistenceTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockPlayersSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _gameService;

    public GameServicePersistenceTests()
    {
        _mockTableStorage = new Mock<ITableStorageClient>();
        _mockPlayersSeeder = new Mock<INbaPlayersSeeder>();
        _mockCardDeck = new Mock<ICardDeckService>();
        _mockLogger = new Mock<ILogger<GameService>>();
        
        _gameService = new GameService(
            _mockTableStorage.Object,
            _mockPlayersSeeder.Object,
            _mockCardDeck.Object,
            null, // No SignalR for unit tests
            _mockLogger.Object);
    }

    [Fact]
    public async Task SaveGameState_UpdatesLastActivity_OnEveryMutation()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var initialLastActivity = gameState.LastActivity;
        
        _mockTableStorage
            .Setup(ts => ts.GetEntityAsync<GameStateEntity>("GameStates", "GameState", "TEST-1234"))
            .ReturnsAsync(GameStateEntity.FromGameState(gameState));
        
        _mockTableStorage
            .Setup(ts => ts.UpsertEntityAsync("GameStates", It.IsAny<GameStateEntity>(), It.IsAny<TableUpdateMode>()))
            .ReturnsAsync(Mock.Of<Response>());
        
        // Act
        await Task.Delay(10); // Ensure time difference
        await _gameService.KeepCardAsync("TEST-1234", "Player1");
        
        // Assert
        _mockTableStorage.Verify(
            ts => ts.UpsertEntityAsync(
                "GameStates", 
                It.Is<GameStateEntity>(e => e.LastActivity > initialLastActivity),
                It.IsAny<TableUpdateMode>()),
            Times.Once);
    }

    [Fact]
    public async Task SaveGameState_RetriesOnETagConflict_UpTo3Times()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var attemptCount = 0;
        
        _mockTableStorage
            .Setup(ts => ts.GetEntityAsync<GameStateEntity>("GameStates", "GameState", "TEST-1234"))
            .ReturnsAsync(GameStateEntity.FromGameState(gameState));
        
        _mockTableStorage
            .Setup(ts => ts.UpsertEntityAsync("GameStates", It.IsAny<GameStateEntity>(), It.IsAny<TableUpdateMode>()))
            .Callback(() => attemptCount++)
            .ThrowsAsync(new RequestFailedException(412, "ETag mismatch"));
        
        // Act & Assert
        await Assert.ThrowsAsync<RequestFailedException>(
            () => _gameService.KeepCardAsync("TEST-1234", "Player1"));
        
        // Should retry 3 times (initial + 2 retries)
        Assert.Equal(3, attemptCount);
    }

    [Fact]
    public async Task SaveGameState_CompletesWithin500ms_ForNFR7Compliance()
    {
        // Arrange
        var gameState = CreateTestGameState();
        
        _mockTableStorage
            .Setup(ts => ts.GetEntityAsync<GameStateEntity>("GameStates", "GameState", "TEST-1234"))
            .ReturnsAsync(GameStateEntity.FromGameState(gameState));
        
        _mockTableStorage
            .Setup(ts => ts.UpsertEntityAsync("GameStates", It.IsAny<GameStateEntity>(), It.IsAny<TableUpdateMode>()))
            .ReturnsAsync(Mock.Of<Response>());
        
        // Act
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        await _gameService.KeepCardAsync("TEST-1234", "Player1");
        stopwatch.Stop();
        
        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 500, 
            $"Save operation took {stopwatch.ElapsedMilliseconds}ms, exceeds 500ms NFR7 requirement");
    }

    [Fact]
    public async Task SaveGameState_LogsPersistenceOperation_AtInformationLevel()
    {
        // Arrange
        var gameState = CreateTestGameState();
        
        _mockTableStorage
            .Setup(ts => ts.GetEntityAsync<GameStateEntity>("GameStates", "GameState", "TEST-1234"))
            .ReturnsAsync(GameStateEntity.FromGameState(gameState));
        
        _mockTableStorage
            .Setup(ts => ts.UpsertEntityAsync("GameStates", It.IsAny<GameStateEntity>(), It.IsAny<TableUpdateMode>()))
            .ReturnsAsync(Mock.Of<Response>());
        
        // Act
        await _gameService.KeepCardAsync("TEST-1234", "Player1");
        
        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Game state persisted for room")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }

    private GameState CreateTestGameState()
    {
        return new GameState
        {
            RoomCode = "TEST-1234",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            Players = new List<PlayerState>
            {
                new PlayerState
                {
                    Name = "Player1",
                    Cards = new List<NbaCard>(),
                    RemainingChanges = 3,
                    IsReady = false,
                    IsActive = true,
                    TurnOrder = 0
                }
            },
            LastActivity = DateTime.UtcNow.AddMinutes(-1),
            IsCompleted = false
        };
    }
}
