using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Features.Rooms;
using NbaCardGame.Server.Shared.Models;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using NbaCardGame.Server.Data.NbaPlayerData;
using Azure;
using Azure.Data.Tables;
using System.Diagnostics;

namespace NbaCardGame.Tests.Features.Game;

public class GameServiceRealtimeSyncTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<IHubContext<RoomHub>> _mockHubContext;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _sut;
    private readonly Mock<IClientProxy> _mockClientProxy;
    private readonly Mock<IHubClients> _mockClients;

    public GameServiceRealtimeSyncTests()
    {
        _mockTableStorage = new Mock<ITableStorageClient>();
        _mockSeeder = new Mock<INbaPlayersSeeder>();
        _mockCardDeck = new Mock<ICardDeckService>();
        _mockHubContext = new Mock<IHubContext<RoomHub>>();
        _mockLogger = new Mock<ILogger<GameService>>();
        _mockClientProxy = new Mock<IClientProxy>();
        _mockClients = new Mock<IHubClients>();

        _mockHubContext.Setup(h => h.Clients).Returns(_mockClients.Object);
        _mockClients.Setup(c => c.Group(It.IsAny<string>())).Returns(_mockClientProxy.Object);

        _sut = new GameService(_mockTableStorage.Object, _mockSeeder.Object, _mockCardDeck.Object, _mockHubContext.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task DrawCardAsync_BroadcastsToSignalRGroup_WithRoomAllSuffix()
    {
        // Arrange
        var gameState = CreateTestGameState();
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        MockPlayersSeeder();

        // Act
        await _sut.DrawCardAsync(gameState.RoomCode, gameState.Players[0].Name);

        // Assert
        _mockClients.Verify(
            c => c.Group($"Room_{gameState.RoomCode}_All"),
            Times.Once,
            "Debe enviar al grupo SignalR Room_{roomCode}_All"
        );
    }

    [Fact]
    public async Task ChangeCardAsync_SendsReceiveGameStateUpdateMethod_WithGameState()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].RemainingChanges = 2;
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        MockPlayersSeeder();

        // Act
        await _sut.ChangeCardAsync(gameState.RoomCode, gameState.Players[0].Name);

        // Assert
        _mockClientProxy.Verify(
            c => c.SendCoreAsync(
                "ReceiveGameStateUpdate",
                It.Is<object[]>(args => args.Length == 1 && args[0] is GameState),
                default
            ),
            Times.Once,
            "Debe invocar método ReceiveGameStateUpdate con el GameState"
        );
    }

    [Fact]
    public async Task KeepCardAsync_CompletesWithin500ms_ForNFR7Compliance()
    {
        // Arrange
        var gameState = CreateTestGameState();
        MockGetGameState(gameState);
        MockUpsertEntityAsync();

        var stopwatch = Stopwatch.StartNew();

        // Act
        await _sut.KeepCardAsync(gameState.RoomCode, gameState.Players[0].Name);

        // Assert
        stopwatch.Stop();
        Assert.True(
            stopwatch.ElapsedMilliseconds < 500,
            $"NFR7: La actualización debe completarse en < 500ms. Tiempo actual: {stopwatch.ElapsedMilliseconds}ms"
        );
    }

    [Fact]
    public async Task AdvancePhaseAsync_BroadcastsAfterPersistence_NotBefore()
    {
        // Arrange
        var gameState = CreateTestGameState();
        MockGetGameState(gameState);

        var operationSequence = new List<string>();

        _mockTableStorage
            .Setup(t => t.UpsertEntityAsync(
                It.IsAny<string>(),
                It.IsAny<ITableEntity>(),
                TableUpdateMode.Replace
            ))
            .Callback(() => operationSequence.Add("Persist"))
            .ReturnsAsync(Mock.Of<Response>());

        _mockClientProxy
            .Setup(c => c.SendCoreAsync(
                It.IsAny<string>(),
                It.IsAny<object[]>(),
                default
            ))
            .Callback(() => operationSequence.Add("Broadcast"))
            .Returns(Task.CompletedTask);

        // Act
        await _sut.AdvancePhaseAsync(gameState.RoomCode);

        // Assert
        Assert.Equal(2, operationSequence.Count);
        Assert.Equal("Persist", operationSequence[0]);
        Assert.Equal("Broadcast", operationSequence[1]);
    }

    private GameState CreateTestGameState()
    {
        return new GameState
        {
            RoomCode = "TEST-SYNC",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            Players = new List<PlayerState>
            {
                new PlayerState { Name = "Alice", IsActive = true, RemainingChanges = 3 },
                new PlayerState { Name = "Bob", IsActive = true, RemainingChanges = 3 }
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

    private void MockPlayersSeeder()
    {
        var testPlayers = new List<NbaCard>
        {
            new NbaCard { Name = "LeBron James", PPG = 27.2, RPG = 7.5, APG = 7.4, SPG = 1.5, ThreePM = 2.1, FGPercent = 50.5 },
            new NbaCard { Name = "Stephen Curry", PPG = 32.0, RPG = 5.5, APG = 6.3, SPG = 1.7, ThreePM = 5.3, FGPercent = 48.2 }
        };
        _mockSeeder.Setup(s => s.GetAllPlayers()).Returns(testPlayers);
    }
}
