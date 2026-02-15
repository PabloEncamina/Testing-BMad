using NbaCardGame.Server.Shared.Models;

namespace NbaCardGame.Server.Features.Game.Models;

public enum GamePhase
{
    CardChanges,    // Phase 1: Draw and change cards
    Steal,          // Phase 2: Steal opportunity
    FinalDraw,       // Phase 3: Add final card
    EndGame       // Game over
}

public class PlayerState
{
    public string Name { get; set; } = string.Empty;
    public List<NbaCard> Cards { get; set; } = new();
    public int RemainingChanges { get; set; } = 3;
    public bool IsReady { get; set; } = false;
    public bool IsActive { get; set; } = true; // false if eliminated
    public int TurnOrder { get; set; }
    public NbaCard? BonusCardDrawn { get; set; } // Carta temporal para que el jugador final elija
    
    public double CalculateTotalStat(string statCategory) => statCategory switch
    {
        "PPG" => Cards.Sum(c => c.PPG),
        "RPG" => Cards.Sum(c => c.RPG),
        "APG" => Cards.Sum(c => c.APG),
        "SPG" => Cards.Sum(c => c.SPG),
        "ThreePM" => Cards.Sum(c => c.ThreePM),
        "FGPercent" => Cards.Count > 0 ? Cards.Average(c => c.FGPercent) : 0,
        _ => 0
    };
}

public class GameState
{
    public string RoomCode { get; set; } = string.Empty;
    public GamePhase CurrentPhase { get; set; } = GamePhase.CardChanges;
    public int CurrentPlayerIndex { get; set; } = 0;
    public string ActiveStat { get; set; } = string.Empty;
    public List<PlayerState> Players { get; set; } = new();
    public List<NbaCard> DeckRemaining { get; set; } = new();
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;
    public bool IsCompleted { get; set; } = false;
    
    // Pause state for player disconnections
    public bool IsPaused { get; set; } = false;
    public string? DisconnectedPlayerId { get; set; }
    public DateTime? PausedAt { get; set; }
    
    public PlayerState? CurrentPlayer => CurrentPlayerIndex < Players.Count ? Players[CurrentPlayerIndex] : null;
    
    public string? WinnerName { get; set; }
    public string? EliminatedPlayerName { get; set; }
    
    public void AdvanceToNextPlayer()
    {
        CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
        LastActivity = DateTime.UtcNow;
    }
    
    public void AdvancePhase()
    {
        CurrentPhase = CurrentPhase switch
        {
            GamePhase.CardChanges => GamePhase.Steal,
            GamePhase.Steal => GamePhase.FinalDraw,
            GamePhase.FinalDraw => CurrentPhase, // Stay in final phase
            _ => CurrentPhase
        };
        CurrentPlayerIndex = 0;
        LastActivity = DateTime.UtcNow;
    }
}
