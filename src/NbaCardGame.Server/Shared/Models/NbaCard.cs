namespace NbaCardGame.Server.Shared.Models;

public class NbaCard
{
    public string Name { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public double PPG { get; set; }  // Points Per Game
    public double RPG { get; set; }  // Rebounds Per Game
    public double APG { get; set; }  // Assists Per Game
    public double SPG { get; set; }  // Steals Per Game
    public double ThreePM { get; set; }  // Three-Pointers Made Per Game
    public double FGPercent { get; set; }  // Field Goal Percentage
}
