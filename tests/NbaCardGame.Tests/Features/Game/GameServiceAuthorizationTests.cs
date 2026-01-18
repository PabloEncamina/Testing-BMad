using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Features.Rooms;
using NbaCardGame.Server.Features.Rooms.Models;
using NbaCardGame.Server.Shared.Models;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.NbaPlayerData;
using Azure.Data.Tables;

namespace NbaCardGame.Tests.Features.Game;

public class GameServiceAuthorizationTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<IHubContext<RoomHub>> _mockHubContext;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _sut;

    public GameServiceAuthorizationTests()
    {
        _mockTableStorage = new Mock<ITableStorageClient>();
        _mockSeeder = new Mock<INbaPlayersSeeder>();
        _mockCardDeck = new Mock<ICardDeckService>();
        _mockHubContext = new Mock<IHubContext<RoomHub>>();
        _mockLogger = new Mock<ILogger<GameService>>();

        _sut = new GameService(
            _mockTableStorage.Object,
            _mockSeeder.Object,
            _mockCardDeck.Object,
            _mockHubContext.Object,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task InitializeGameAsync_OnlyCreatorCanStart_ThrowsUnauthorizedAccessException_WhenNotCreator()
    {
        // Arrange
        var room = new Room
        {
            RoomCode = "TEST123",
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var requestingPlayerName = "Bob"; // Not the creator

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _sut.InitializeGameAsync(room.RoomCode, room, requestingPlayerName)
        );

        Assert.Contains("Only the room creator", exception.Message);
        Assert.Contains("Alice", exception.Message);
    }

    [Fact]
    public async Task InitializeGameAsync_CreatorCanStart_SucceedsWhenCreator()
    {
        // Arrange
        var room = new Room
        {
            RoomCode = "TEST123",
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var requestingPlayerName = "Alice"; // Is the creator

        var allPlayers = new List<NbaCard>
        {
            new NbaCard { Name = "Player1", PPG = 25.0 },
            new NbaCard { Name = "Player2", PPG = 20.0 },
            new NbaCard { Name = "Player3", PPG = 18.0 }
        };

        _mockSeeder.Setup(s => s.GetAllPlayers()).Returns(allPlayers);
        _mockCardDeck.Setup(c => c.ShuffleDeck(It.IsAny<List<NbaCard>>()))
            .Returns(allPlayers);
        _mockCardDeck.Setup(c => c.DrawCard(It.IsAny<List<NbaCard>>()))
            .Returns(allPlayers[0]);

        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();
        mockClients.Setup(c => c.Group(It.IsAny<string>())).Returns(mockClientProxy.Object);
        _mockHubContext.Setup(h => h.Clients).Returns(mockClients.Object);

        // Act
        var result = await _sut.InitializeGameAsync(room.RoomCode, room, requestingPlayerName);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(room.RoomCode, result.RoomCode);
        Assert.Equal(GamePhase.CardChanges, result.CurrentPhase);
        
        _mockTableStorage.Verify(
            t => t.UpsertEntityAsync(
                It.IsAny<string>(),
                It.IsAny<ITableEntity>(),
                TableUpdateMode.Replace
            ),
            Times.Once
        );
    }

    [Theory]
    [InlineData("alice", "Alice")] // Case insensitive
    [InlineData("ALICE", "Alice")]
    [InlineData("Alice", "alice")]
    public async Task InitializeGameAsync_CaseInsensitiveCreatorCheck_Succeeds(string requestingName, string creatorName)
    {
        // Arrange
        var room = new Room
        {
            RoomCode = "TEST123",
            CreatorName = creatorName,
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var allPlayers = new List<NbaCard>
        {
            new NbaCard { Name = "Player1", PPG = 25.0 },
            new NbaCard { Name = "Player2", PPG = 20.0 }
        };

        _mockSeeder.Setup(s => s.GetAllPlayers()).Returns(allPlayers);
        _mockCardDeck.Setup(c => c.ShuffleDeck(It.IsAny<List<NbaCard>>()))
            .Returns(allPlayers);
        _mockCardDeck.Setup(c => c.DrawCard(It.IsAny<List<NbaCard>>()))
            .Returns(allPlayers[0]);

        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();
        mockClients.Setup(c => c.Group(It.IsAny<string>())).Returns(mockClientProxy.Object);
        _mockHubContext.Setup(h => h.Clients).Returns(mockClients.Object);

        // Act & Assert - Should not throw
        var result = await _sut.InitializeGameAsync(room.RoomCode, room, requestingName);
        Assert.NotNull(result);
    }
}
