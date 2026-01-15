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

public class GameServiceFinalDrawTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockPlayersSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _gameService;

    public GameServiceFinalDrawTests()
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
    public async Task FinalDrawCardAsync_LastPlayerDrawsCard()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        var bonusCard = new NbaCard
        {
            Name = "Michael Jordan",
            PhotoUrl = string.Empty,
            PPG = 30.1,
            RPG = 6.2,
            APG = 5.3,
            SPG = 2.3,
            ThreePM = 1.7,
            FGPercent = 49.7
        };
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(cd => cd.DrawCard(It.IsAny<List<NbaCard>>())).Returns(bonusCard);

        // Act
        var result = await _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name);

        // Assert
        var resultLastPlayer = result.Players.OrderByDescending(p => p.TurnOrder).First();
        Assert.Equal(2, resultLastPlayer.Cards.Count);
        Assert.Equal("Michael Jordan", resultLastPlayer.Cards[1].Name);
    }

    [Fact]
    public async Task FinalDrawCardAsync_MarksPlayerAsReady()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(cd => cd.DrawCard(It.IsAny<List<NbaCard>>())).Returns(CreateCard("Test Player"));

        // Act
        var result = await _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name);

        // Assert
        var resultLastPlayer = result.Players.OrderByDescending(p => p.TurnOrder).First();
        Assert.True(resultLastPlayer.IsReady);
    }

    [Fact]
    public async Task FinalDrawCardAsync_CalculatesFinalResults()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        gameState.ActiveStat = "PPG";
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 27.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 20.0);
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(cd => cd.DrawCard(It.IsAny<List<NbaCard>>())).Returns(CreateCard("Jordan", ppg: 30.1));

        // Act
        var result = await _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name);

        // Assert
        Assert.True(result.IsCompleted);
        Assert.NotNull(result.WinnerName);
        Assert.NotNull(result.EliminatedPlayerName);
        Assert.Equal("Player2", result.WinnerName); // Last player: 20 + 30.1 = 50.1 (highest)
        Assert.Equal("Player1", result.EliminatedPlayerName); // 27.5 (lowest)
    }

    [Fact]
    public async Task FinalDrawCardAsync_ThrowsException_WhenNotFinalDrawPhase()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal;
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name));
        Assert.Contains("Final draw is only allowed in Phase 3", ex.Message);
    }

    [Fact]
    public async Task FinalDrawCardAsync_ThrowsException_WhenNotLastPlayer()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        var firstPlayer = gameState.Players.OrderBy(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.FinalDrawCardAsync("TEST-1234", firstPlayer.Name));
        Assert.Contains("Only the last player in turn order can draw the final card", ex.Message);
    }

    [Fact]
    public async Task FinalDrawCardAsync_ThrowsException_WhenAlreadyDrawn()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        lastPlayer.Cards.Add(CreateCard("Already Drawn"));
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name));
        Assert.Contains("Final card has already been drawn", ex.Message);
    }

    [Fact]
    public async Task FinalDrawCardAsync_ThrowsException_WhenDeckEmpty()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        gameState.DeckRemaining.Clear();
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name));
        Assert.Contains("No cards remaining in deck", ex.Message);
    }

    [Fact]
    public async Task FinalDrawCardAsync_PersistsToAzure()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.FinalDraw;
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(cd => cd.DrawCard(It.IsAny<List<NbaCard>>())).Returns(CreateCard("Test Player"));

        // Act
        await _gameService.FinalDrawCardAsync("TEST-1234", lastPlayer.Name);

        // Assert
        _mockTableStorage.Verify(ts => ts.UpsertEntityAsync(
            "GameStates",
            It.IsAny<GameStateEntity>(),
            Azure.Data.Tables.TableUpdateMode.Replace), Times.Once);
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

    private NbaCard CreateCard(string name)
    {
        return new NbaCard
        {
            Name = name,
            PhotoUrl = string.Empty,
            PPG = 20.0,
            RPG = 5.0,
            APG = 5.0,
            SPG = 1.0,
            ThreePM = 2.0,
            FGPercent = 45.0
        };
    }

    private NbaCard CreateCard(string name, double ppg)
    {
        return new NbaCard
        {
            Name = name,
            PhotoUrl = string.Empty,
            PPG = ppg,
            RPG = 5.0,
            APG = 5.0,
            SPG = 1.0,
            ThreePM = 2.0,
            FGPercent = 45.0
        };
    }

    private GameState CreateTestGameState()
    {
        var player1 = new PlayerState
        {
            Name = "Player1",
            Cards = new List<NbaCard> { CreateCard("LeBron James") },
            RemainingChanges = 0,
            IsReady = false,
            IsActive = true,
            TurnOrder = 0
        };

        var player2 = new PlayerState
        {
            Name = "Player2",
            Cards = new List<NbaCard> { CreateCard("Stephen Curry") },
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
            DeckRemaining = new List<NbaCard> { CreateCard("Deck Card 1"), CreateCard("Deck Card 2") },
            LastActivity = DateTime.UtcNow,
            IsCompleted = false
        };
    }
}
