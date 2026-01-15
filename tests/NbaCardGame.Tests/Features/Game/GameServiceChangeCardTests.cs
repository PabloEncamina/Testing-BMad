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

public class GameServiceChangeCardTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<INbaPlayersSeeder> _mockPlayersSeeder;
    private readonly Mock<ICardDeckService> _mockCardDeck;
    private readonly Mock<ILogger<GameService>> _mockLogger;
    private readonly GameService _gameService;

    public GameServiceChangeCardTests()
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
    public async Task ChangeCardAsync_ValidTurn_ReturnsOldCardToDeck()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var oldCardName = gameState.Players[0].Cards[0].Name;
        var initialDeckCount = gameState.DeckRemaining.Count;
        var newCard = CreateNewCard();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(s => s.DrawCard(It.IsAny<List<NbaCard>>())).Returns(newCard);

        // Act
        var result = await _gameService.ChangeCardAsync(gameState.RoomCode, "Alice");

        // Assert - Verify deck increased by 1 (old card added) then decreased by 1 (new card drawn)
        // Net effect: same count but old card should be in there
        Assert.Contains(result.DeckRemaining, card => card.Name == oldCardName);
    }

    [Fact]
    public async Task ChangeCardAsync_ValidTurn_DrawsNewCardFromDeck()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var newCard = CreateNewCard();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(s => s.DrawCard(It.IsAny<List<NbaCard>>())).Returns(newCard);

        // Act
        var result = await _gameService.ChangeCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Single(result.Players[0].Cards);
        Assert.Equal(newCard.Name, result.Players[0].Cards[0].Name);
        _mockCardDeck.Verify(s => s.DrawCard(It.IsAny<List<NbaCard>>()), Times.Once);
    }

    [Fact]
    public async Task ChangeCardAsync_ValidTurn_DecrementsRemainingChanges()
    {
        // Arrange
        var gameState = CreateTestGameState();
        var initialChanges = gameState.Players[0].RemainingChanges;
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(s => s.DrawCard(It.IsAny<List<NbaCard>>())).Returns(CreateNewCard());

        // Act
        var result = await _gameService.ChangeCardAsync(gameState.RoomCode, "Alice");

        // Assert
        Assert.Equal(initialChanges - 1, result.Players[0].RemainingChanges);
    }

    [Fact]
    public async Task ChangeCardAsync_NotPlayerTurn_ThrowsInvalidOperationException()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPlayerIndex = 1; // Bob's turn
        
        MockGetGameState(gameState);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.ChangeCardAsync(gameState.RoomCode, "Alice"));
        
        Assert.Contains("not your turn", exception.Message.ToLower());
    }

    [Fact]
    public async Task ChangeCardAsync_WrongPhase_ThrowsInvalidOperationException()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.CurrentPhase = GamePhase.Steal; // Wrong phase
        
        MockGetGameState(gameState);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.ChangeCardAsync(gameState.RoomCode, "Alice"));
        
        Assert.Contains("phase", exception.Message.ToLower());
    }

    [Fact]
    public async Task ChangeCardAsync_NoRemainingChanges_ThrowsInvalidOperationException()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].RemainingChanges = 0;
        
        MockGetGameState(gameState);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _gameService.ChangeCardAsync(gameState.RoomCode, "Alice"));
        
        Assert.Contains("no remaining", exception.Message.ToLower());
    }

    [Fact]
    public async Task ChangeCardAsync_ValidAction_PersistsGameState()
    {
        // Arrange
        var gameState = CreateTestGameState();
        
        MockGetGameState(gameState);
        MockUpsertEntityAsync();
        _mockCardDeck.Setup(s => s.DrawCard(It.IsAny<List<NbaCard>>())).Returns(CreateNewCard());

        // Act
        await _gameService.ChangeCardAsync(gameState.RoomCode, "Alice");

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
            RoomCode = "TEST-CHANGE",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            DeckRemaining = new List<NbaCard>
            {
                new NbaCard { Name = "Kevin Durant", PPG = 28.0 },
                new NbaCard { Name = "Giannis", PPG = 30.0 }
            },
            Players = new List<PlayerState>
            {
                new PlayerState 
                { 
                    Name = "Alice", 
                    IsActive = true, 
                    RemainingChanges = 3,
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

    private NbaCard CreateNewCard()
    {
        return new NbaCard
        {
            Name = "Luka Doncic",
            PPG = 33.5,
            RPG = 8.0,
            APG = 9.0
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
