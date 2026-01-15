using Azure;
using Azure.Data.Tables;
using NbaCardGame.Server.Features.Rooms.Models;
using System.Text.Json;

namespace NbaCardGame.Server.Data.AzureTables.TableEntities;

public class RoomEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "Room";
    public string RowKey { get; set; } = string.Empty; // RoomCode
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    // Room properties serialized as strings
    public string RoomCode { get; set; } = string.Empty;
    public string CreatorName { get; set; } = string.Empty;
    public string SelectedStat { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PlayerNamesJson { get; set; } = "[]";
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivity { get; set; }
    public int MaxPlayers { get; set; } = 4;
    
    public static RoomEntity FromRoom(Room room)
    {
        return new RoomEntity
        {
            PartitionKey = "Room",
            RowKey = room.RoomCode,
            RoomCode = room.RoomCode,
            CreatorName = room.CreatorName,
            SelectedStat = room.SelectedStat.ToString(),
            Status = room.Status.ToString(),
            PlayerNamesJson = JsonSerializer.Serialize(room.PlayerNames),
            CreatedAt = room.CreatedAt,
            LastActivity = room.LastActivity,
            MaxPlayers = room.MaxPlayers
        };
    }
    
    public Room ToRoom()
    {
        return new Room
        {
            RoomCode = RoomCode,
            CreatorName = CreatorName,
            SelectedStat = Enum.Parse<StatCategory>(SelectedStat),
            Status = Enum.Parse<RoomStatus>(Status),
            PlayerNames = JsonSerializer.Deserialize<List<string>>(PlayerNamesJson) ?? new(),
            CreatedAt = CreatedAt,
            LastActivity = LastActivity,
            MaxPlayers = MaxPlayers
        };
    }
}
