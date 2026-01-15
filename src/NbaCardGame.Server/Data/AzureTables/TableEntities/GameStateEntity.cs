using Azure;
using Azure.Data.Tables;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Shared.Models;
using System.Text.Json;

namespace NbaCardGame.Server.Data.AzureTables.TableEntities;

public class GameStateEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "GameState";
    public string RowKey { get; set; } = string.Empty; // RoomCode
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public string RoomCode { get; set; } = string.Empty;
    public string CurrentPhase { get; set; } = string.Empty;
    public int CurrentPlayerIndex { get; set; }
    public string ActiveStat { get; set; } = string.Empty;
    public string PlayersJson { get; set; } = "[]";    public string DeckRemainingJson { get; set; } = "[]";    public DateTime LastActivity { get; set; }
    public bool IsCompleted { get; set; }
    public string? WinnerName { get; set; }
    public string? EliminatedPlayerName { get; set; }
    
    public static GameStateEntity FromGameState(GameState gameState)
    {
        return new GameStateEntity
        {
            PartitionKey = "GameState",
            RowKey = gameState.RoomCode,
            RoomCode = gameState.RoomCode,
            CurrentPhase = gameState.CurrentPhase.ToString(),
            CurrentPlayerIndex = gameState.CurrentPlayerIndex,
            ActiveStat = gameState.ActiveStat,
            PlayersJson = JsonSerializer.Serialize(gameState.Players),
            DeckRemainingJson = JsonSerializer.Serialize(gameState.DeckRemaining),
            LastActivity = gameState.LastActivity,
            IsCompleted = gameState.IsCompleted,
            WinnerName = gameState.WinnerName,
            EliminatedPlayerName = gameState.EliminatedPlayerName
        };
    }
    
    public GameState ToGameState()
    {
        return new GameState
        {
            RoomCode = RoomCode,
            CurrentPhase = Enum.Parse<GamePhase>(CurrentPhase),
            CurrentPlayerIndex = CurrentPlayerIndex,
            ActiveStat = ActiveStat,
            Players = JsonSerializer.Deserialize<List<PlayerState>>(PlayersJson) ?? new(),
            DeckRemaining = JsonSerializer.Deserialize<List<NbaCard>>(DeckRemainingJson) ?? new(),
            LastActivity = LastActivity,
            IsCompleted = IsCompleted,
            WinnerName = WinnerName,
            EliminatedPlayerName = EliminatedPlayerName
        };
    }
}
