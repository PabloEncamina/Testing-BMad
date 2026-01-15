using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Shared.Models;
using Xunit;

namespace NbaCardGame.Tests.Features.Game;

public class GameEngineTests
{
    private readonly GameEngine _gameEngine;

    public GameEngineTests()
    {
        _gameEngine = new GameEngine();
    }

    [Fact]
    public void CalculateFinalResults_DeterminesWinnerByHighestStat()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 27.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 31.2);
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 25.1);
        gameState.ActiveStat = "PPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player2", result.WinnerName);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public void CalculateFinalResults_DeterminesEliminatedPlayerByLowestStat()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 27.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 31.2);
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 25.1);
        gameState.ActiveStat = "PPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player3", result.EliminatedPlayerName);
    }

    [Fact]
    public void CalculateFinalResults_LastPlayerBonusCard_AddsBothCardsStats()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 27.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 20.0);
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 15.0);
        
        // Last player (TurnOrder = 2) draws bonus card
        var lastPlayer = gameState.Players.OrderByDescending(p => p.TurnOrder).First();
        lastPlayer.Cards.Add(CreateCard("Jordan", ppg: 18.0)); // 15 + 18 = 33
        
        gameState.ActiveStat = "PPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player3", result.WinnerName); // 33 total beats 27.5 and 20
        Assert.Equal("Player2", result.EliminatedPlayerName); // 20 is lowest
    }

    [Fact]
    public void CalculateFinalResults_TiebreakByTurnOrder_Winner()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 25.0);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 25.0); // Same score
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 20.0);
        gameState.ActiveStat = "PPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        // Player1 (TurnOrder=0) should win over Player2 (TurnOrder=1) due to tiebreaker
        Assert.Equal("Player1", result.WinnerName);
    }

    [Fact]
    public void CalculateFinalResults_TiebreakByTurnOrder_Eliminated()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 30.0);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 20.0);
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 20.0); // Same lowest score
        gameState.ActiveStat = "PPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        // Player2 (TurnOrder=1) should be eliminated over Player3 (TurnOrder=2) due to tiebreaker
        Assert.Equal("Player2", result.EliminatedPlayerName);
    }

    [Fact]
    public void CalculateFinalResults_WorksWithDifferentStats_RPG()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", rpg: 7.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", rpg: 5.2);
        gameState.Players[2].Cards[0] = CreateCard("Durant", rpg: 9.1);
        gameState.ActiveStat = "RPG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player3", result.WinnerName); // 9.1
        Assert.Equal("Player2", result.EliminatedPlayerName); // 5.2
    }

    [Fact]
    public void CalculateFinalResults_WorksWithDifferentStats_APG()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", apg: 8.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", apg: 6.2);
        gameState.Players[2].Cards[0] = CreateCard("Durant", apg: 5.1);
        gameState.ActiveStat = "APG";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player1", result.WinnerName); // 8.5
        Assert.Equal("Player3", result.EliminatedPlayerName); // 5.1
    }

    [Fact]
    public void CalculateFinalResults_WorksWithFGPercent_UsesAverage()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", fgPercent: 50.0);
        gameState.Players[1].Cards[0] = CreateCard("Curry", fgPercent: 48.0);
        gameState.Players[2].Cards[0] = CreateCard("Durant", fgPercent: 52.0);
        
        // Last player has bonus card - should average FG%
        var lastPlayer = gameState.Players[2];
        lastPlayer.Cards.Add(CreateCard("Jordan", fgPercent: 46.0)); // Average: (52 + 46) / 2 = 49
        
        gameState.ActiveStat = "FGPercent";

        // Act
        var result = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal("Player1", result.WinnerName); // 50%
        Assert.Equal("Player2", result.EliminatedPlayerName); // 48%
    }

    [Fact]
    public void CalculateFinalResults_ThrowsException_WhenNoPlayers()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players.Clear();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(
            () => _gameEngine.CalculateFinalResults(gameState));
        Assert.Contains("Cannot calculate results with no players", ex.Message);
    }

    [Fact]
    public void CalculateFinalResults_Deterministic_SameInputSameOutput()
    {
        // Arrange
        var gameState = CreateTestGameState();
        gameState.Players[0].Cards[0] = CreateCard("LeBron", ppg: 27.5);
        gameState.Players[1].Cards[0] = CreateCard("Curry", ppg: 31.2);
        gameState.Players[2].Cards[0] = CreateCard("Durant", ppg: 25.1);
        gameState.ActiveStat = "PPG";

        // Act
        var result1 = _gameEngine.CalculateFinalResults(gameState);
        var result2 = _gameEngine.CalculateFinalResults(gameState);

        // Assert
        Assert.Equal(result1.WinnerName, result2.WinnerName);
        Assert.Equal(result1.EliminatedPlayerName, result2.EliminatedPlayerName);
    }

    private NbaCard CreateCard(string name, double ppg = 20.0, double rpg = 5.0, double apg = 5.0, 
        double spg = 1.0, double threePM = 2.0, double fgPercent = 45.0)
    {
        return new NbaCard
        {
            Name = name,
            PhotoUrl = string.Empty,
            PPG = ppg,
            RPG = rpg,
            APG = apg,
            SPG = spg,
            ThreePM = threePM,
            FGPercent = fgPercent
        };
    }

    private GameState CreateTestGameState()
    {
        var player1 = new PlayerState
        {
            Name = "Player1",
            Cards = new List<NbaCard> { CreateCard("Default1") },
            RemainingChanges = 0,
            IsReady = true,
            IsActive = true,
            TurnOrder = 0
        };

        var player2 = new PlayerState
        {
            Name = "Player2",
            Cards = new List<NbaCard> { CreateCard("Default2") },
            RemainingChanges = 0,
            IsReady = true,
            IsActive = true,
            TurnOrder = 1
        };

        var player3 = new PlayerState
        {
            Name = "Player3",
            Cards = new List<NbaCard> { CreateCard("Default3") },
            RemainingChanges = 0,
            IsReady = true,
            IsActive = true,
            TurnOrder = 2
        };

        return new GameState
        {
            RoomCode = "TEST-1234",
            CurrentPhase = GamePhase.FinalDraw,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            Players = new List<PlayerState> { player1, player2, player3 },
            DeckRemaining = new List<NbaCard>(),
            LastActivity = DateTime.UtcNow,
            IsCompleted = false
        };
    }
}
