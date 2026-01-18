using Microsoft.AspNetCore.SignalR;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Rooms.Models;
using NbaCardGame.Server.Shared.Models;

namespace NbaCardGame.Server.Features.Rooms;

public class RoomHub : Hub
{
    private readonly IRoomService _roomService;
    private readonly IGameService _gameService;
    private readonly ILogger<RoomHub> _logger;

    public RoomHub(IRoomService roomService, IGameService gameService, ILogger<RoomHub> logger)
    {
        _roomService = roomService;
        _gameService = gameService;
        _logger = logger;
    }

    public async Task JoinRoomGroup(string roomCode, PlayerRole role = PlayerRole.Player)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));

            // Add to general room group (Room_{code}_All) for all updates
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_All");
            
            // Add to role-specific group
            if (role == PlayerRole.Spectator)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Spectators");
                _logger.LogInformation("Connection {ConnectionId} joined room {RoomCode} as Spectator", Context.ConnectionId, roomCode);
            }
            else
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Players");
                _logger.LogInformation("Connection {ConnectionId} joined room {RoomCode} as Player", Context.ConnectionId, roomCode);
            }
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid room code provided for JoinRoomGroup");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to join room {RoomCode}", roomCode);
            throw;
        }
    }

    public async Task LeaveRoomGroup(string roomCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));

            // Remove from all possible groups
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Room_{roomCode}_All");
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Players");
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Spectators");
            _logger.LogInformation("Connection {ConnectionId} left room {RoomCode}", Context.ConnectionId, roomCode);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid room code provided for LeaveRoomGroup");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to leave room {RoomCode}", roomCode);
            throw;
        }
    }

    public async Task NotifyRoomUpdate(string roomCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));

            var room = await _roomService.GetRoomAsync(roomCode);
            if (room != null)
            {
                await Clients.Group($"Room_{roomCode}_All").SendAsync("RoomUpdated", room);
                _logger.LogDebug("Room {RoomCode} update broadcast to all", roomCode);
            }
            else
            {
                _logger.LogWarning("Room {RoomCode} not found for update notification", roomCode);
            }
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid room code provided for NotifyRoomUpdate");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to notify room update for {RoomCode}", roomCode);
            throw;
        }
    }

    public async Task NotifyGameStarted(string roomCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));

            await Clients.Group($"Room_{roomCode}_All").SendAsync("GameStarted", roomCode);
            _logger.LogInformation("Game started notification sent to room {RoomCode}", roomCode);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid room code provided for NotifyGameStarted");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to notify game started for {RoomCode}", roomCode);
            throw;
        }
    }

    public async Task TriggerRevealAsync(string roomCode, string playerName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));
            
            if (string.IsNullOrWhiteSpace(playerName))
                throw new ArgumentException("Player name cannot be empty", nameof(playerName));

            // Validate game is completed
            var gameState = await _gameService.GetGameStateAsync(roomCode);
            if (gameState == null)
                throw new InvalidOperationException($"Game not found for room {roomCode}");
            
            if (!gameState.IsCompleted)
                throw new InvalidOperationException("Cannot trigger reveal - game is not completed");

            // Validate player is room creator
            var room = await _roomService.GetRoomAsync(roomCode);
            if (room == null)
                throw new InvalidOperationException($"Room not found: {roomCode}");
            
            if (room.CreatorName != playerName)
                throw new InvalidOperationException("Only the room creator can trigger the reveal");

            // Broadcast countdown to all participants
            await Clients.Group($"Room_{roomCode}_All").SendAsync("ReceiveRevealCountdown");
            _logger.LogInformation("Reveal countdown triggered for room {RoomCode} by creator {PlayerName}", roomCode, playerName);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid arguments for TriggerRevealAsync");
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for TriggerRevealAsync in room {RoomCode}", roomCode);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to trigger reveal for room {RoomCode}", roomCode);
            throw;
        }
    }

    public async Task StartNewRoundAsync(string roomCode, string playerName, string? newStat = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty", nameof(roomCode));
            
            if (string.IsNullOrWhiteSpace(playerName))
                throw new ArgumentException("Player name cannot be empty", nameof(playerName));

            // Validate game is completed
            var gameState = await _gameService.GetGameStateAsync(roomCode);
            if (gameState == null)
                throw new InvalidOperationException($"Game not found for room {roomCode}");
            
            if (!gameState.IsCompleted)
                throw new InvalidOperationException("Cannot start new round - current game is not completed");

            // Validate player is room creator
            var room = await _roomService.GetRoomAsync(roomCode);
            if (room == null)
                throw new InvalidOperationException($"Room not found: {roomCode}");
            
            if (room.CreatorName != playerName)
                throw new InvalidOperationException("Only the room creator can start a new round");

            // Update stat if provided
            if (!string.IsNullOrWhiteSpace(newStat) && Enum.TryParse<StatCategory>(newStat, out var statCategory))
            {
                room.SelectedStat = statCategory;
                await _roomService.UpdateRoomAsync(room);
            }

            // Initialize new game with same players
            await _gameService.InitializeGameAsync(roomCode, room, playerName);
            
            // Notify all players to refresh
            await Clients.Group($"Room_{roomCode}_All").SendAsync("NewRoundStarted", roomCode);
            _logger.LogInformation("New round started for room {RoomCode} by creator {PlayerName}", roomCode, playerName);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid arguments for StartNewRoundAsync");
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for StartNewRoundAsync in room {RoomCode}", roomCode);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start new round for room {RoomCode}", roomCode);
            throw;
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            // Try to find which room this connection was in
            var connectionId = Context.ConnectionId;
            _logger.LogInformation("Connection {ConnectionId} disconnected", connectionId);

            // Note: In a production scenario, you'd maintain a connection-to-room mapping
            // For now, we'll rely on the client to handle reconnection and state restoration
            // The game will be paused via the GameService if needed

            await base.OnDisconnectedAsync(exception);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in OnDisconnectedAsync for connection {ConnectionId}", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
