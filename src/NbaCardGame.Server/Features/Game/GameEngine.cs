using NbaCardGame.Server.Features.Game.Models;

namespace NbaCardGame.Server.Features.Game;

/// <summary>
/// Game calculation logic for determining winners and losers
/// </summary>
public interface IGameEngine
{
    /// <summary>
    /// Calculates final results and determines winner and eliminated player
    /// </summary>
    /// <param name="gameState">Current game state</param>
    /// <returns>Updated game state with winner and eliminated player set</returns>
    GameState CalculateFinalResults(GameState gameState);
}

public class GameEngine : IGameEngine
{
    public GameState CalculateFinalResults(GameState gameState)
    {
        if (gameState.Players.Count == 0)
        {
            throw new InvalidOperationException("Cannot calculate results with no players");
        }

        // Calculate combined stat value for each player
        var playerScores = gameState.Players
            .Select(player => new
            {
                Player = player,
                Score = player.CalculateTotalStat(gameState.ActiveStat)
            })
            .ToList();

        // Find winner (highest score, ties broken by TurnOrder)
        var winner = playerScores
            .OrderByDescending(ps => ps.Score)
            .ThenBy(ps => ps.Player.TurnOrder)
            .First();

        // Find eliminated player (lowest score, ties broken by TurnOrder)
        var eliminated = playerScores
            .OrderBy(ps => ps.Score)
            .ThenBy(ps => ps.Player.TurnOrder)
            .First();

        // Update game state
        gameState.WinnerName = winner.Player.Name;
        gameState.EliminatedPlayerName = eliminated.Player.Name;
        gameState.IsCompleted = true;
gameState.CurrentPhase = GamePhase.EndGame;
        return gameState;
    }
}
