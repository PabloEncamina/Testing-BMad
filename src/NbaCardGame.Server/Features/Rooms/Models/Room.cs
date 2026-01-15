namespace NbaCardGame.Server.Features.Rooms.Models;

public enum RoomStatus
{
    Waiting,
    InProgress,
    Completed
}

public enum StatCategory
{
    PPG,    // Points Per Game
    RPG,    // Rebounds Per Game
    APG,    // Assists Per Game
    SPG,    // Steals Per Game
    ThreePM, // Three-Pointers Made
    FGPercent // Field Goal Percentage
}

public class Room
{
    public string RoomCode { get; set; } = string.Empty;
    public string CreatorName { get; set; } = string.Empty;
    public StatCategory SelectedStat { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Waiting;
    public List<string> PlayerNames { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;
    public int MaxPlayers { get; set; } = 4;
    
    public bool IsFull => PlayerNames.Count >= MaxPlayers;
    public bool CanStart => PlayerNames.Count >= 2 && PlayerNames.Count <= MaxPlayers;
}
