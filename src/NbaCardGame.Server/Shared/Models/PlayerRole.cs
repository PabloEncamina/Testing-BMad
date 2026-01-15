namespace NbaCardGame.Server.Shared.Models;

/// <summary>
/// Represents the role of a user in the game
/// </summary>
public enum PlayerRole
{
    /// <summary>
    /// Active player who can perform game actions
    /// </summary>
    Player = 1,

    /// <summary>
    /// Spectator who can only view the game
    /// </summary>
    Spectator = 2
}
