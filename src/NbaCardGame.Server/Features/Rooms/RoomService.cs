using Microsoft.AspNetCore.SignalR;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using NbaCardGame.Server.Features.Rooms.Models;

namespace NbaCardGame.Server.Features.Rooms;

public interface IRoomService
{
    Task<Room> CreateRoomAsync(string creatorName, StatCategory selectedStat);
    Task<Room?> GetRoomAsync(string roomCode);
    Task<Room> AddPlayerAsync(string roomCode, string playerName);
    Task<Room> UpdateRoomStatusAsync(string roomCode, RoomStatus newStatus, string? requestingPlayerName = null);
    Task<Room> UpdateRoomAsync(Room room);
}

public class RoomService : IRoomService
{
    private readonly ITableStorageClient _tableStorageClient;
    private readonly ILogger<RoomService> _logger;
    private readonly IHubContext<RoomHub>? _hubContext;
    private const string RoomsTable = "Rooms";
    private static readonly Random _random = new();

    public RoomService(ITableStorageClient tableStorageClient, ILogger<RoomService> logger, IHubContext<RoomHub>? hubContext = null)
    {
        _tableStorageClient = tableStorageClient;
        _logger = logger;
        _hubContext = hubContext;
    }

    public async Task<Room> CreateRoomAsync(string creatorName, StatCategory selectedStat)
    {
        var roomCode = GenerateUniqueRoomCode();
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = creatorName,
            SelectedStat = selectedStat,
            Status = RoomStatus.Waiting,
            PlayerNames = new List<string> { creatorName },
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow,
            MaxPlayers = 4
        };

        var entity = RoomEntity.FromRoom(room);
        await _tableStorageClient.UpsertEntityAsync(RoomsTable, entity);
        
        _logger.LogInformation("Room {RoomCode} created by {CreatorName} with stat {Stat}", 
            roomCode, creatorName, selectedStat);
        
        return room;
    }

    public async Task<Room?> GetRoomAsync(string roomCode)
    {
        try
        {
            var entity = await _tableStorageClient.GetEntityAsync<RoomEntity>(RoomsTable, "Room", roomCode);
            return entity?.ToRoom();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve room {RoomCode}", roomCode);
            return null;
        }
    }

    public async Task<Room> AddPlayerAsync(string roomCode, string playerName)
    {
        var room = await GetRoomAsync(roomCode);
        if (room == null)
        {
            throw new InvalidOperationException($"Room {roomCode} not found");
        }

        if (room.IsFull)
        {
            throw new InvalidOperationException($"Room {roomCode} is full");
        }

        if (room.Status != RoomStatus.Waiting)
        {
            throw new InvalidOperationException($"Room {roomCode} is not accepting players (status: {room.Status})");
        }

        if (room.PlayerNames.Contains(playerName))
        {
            throw new InvalidOperationException($"Player {playerName} is already in the room");
        }

        room.PlayerNames.Add(playerName);
        room.LastActivity = DateTime.UtcNow;

        var entity = RoomEntity.FromRoom(room);
        await _tableStorageClient.UpsertEntityAsync(RoomsTable, entity);
        
        _logger.LogInformation("Player {PlayerName} joined room {RoomCode}", playerName, roomCode);
        
        // Notify room update via SignalR
        if (_hubContext != null)
        {
            await _hubContext.Clients.Group($"Room_{roomCode}_All").SendAsync("RoomUpdated", room);
        }
        
        return room;
    }

    public async Task<Room> UpdateRoomStatusAsync(string roomCode, RoomStatus newStatus, string? requestingPlayerName = null)
    {
        var room = await GetRoomAsync(roomCode);
        if (room == null)
        {
            throw new InvalidOperationException($"Room {roomCode} not found");
        }

        // Authorization: Only creator can change status to InProgress (start game)
        if (newStatus == RoomStatus.InProgress && requestingPlayerName != null)
        {
            if (!room.CreatorName.Equals(requestingPlayerName, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException($"Only the room creator ({room.CreatorName}) can start the game");
            }
        }

        room.Status = newStatus;
        room.LastActivity = DateTime.UtcNow;

        var entity = RoomEntity.FromRoom(room);
        await _tableStorageClient.UpsertEntityAsync(RoomsTable, entity);
        
        _logger.LogInformation("Room {RoomCode} status changed to {Status}", roomCode, newStatus);
        
        // Notify status change via SignalR
        if (_hubContext != null)
        {
            await _hubContext.Clients.Group($"Room_{roomCode}_All").SendAsync("RoomUpdated", room);
            if (newStatus == RoomStatus.InProgress)
            {
                await _hubContext.Clients.Group($"Room_{roomCode}_All").SendAsync("GameStarted", roomCode);
            }
        }
        
        return room;
    }

    public async Task<Room> UpdateRoomAsync(Room room)
    {
        room.LastActivity = DateTime.UtcNow;
        var entity = RoomEntity.FromRoom(room);
        await _tableStorageClient.UpsertEntityAsync(RoomsTable, entity);
        
        _logger.LogInformation("Room {RoomCode} updated", room.RoomCode);
        
        // Notify update via SignalR
        if (_hubContext != null)
        {
            await _hubContext.Clients.Group($"Room_{room.RoomCode}_All").SendAsync("RoomUpdated", room);
        }
        
        return room;
    }

    private string GenerateUniqueRoomCode()
    {
        // Format: DRAFT-XXXX where X is alphanumeric (excluding ambiguous characters: 0, O, I, l)
        const string chars = "123456789ABCDEFGHJKLMNPQRSTUVWXYZ";
        var code = new char[4];
        for (int i = 0; i < 4; i++)
        {
            code[i] = chars[_random.Next(chars.Length)];
        }
        return $"DRAFT-{new string(code)}";
    }
}
