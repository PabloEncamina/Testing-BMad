using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;

namespace NbaCardGame.Server.Features.Rooms;

public class RoomCleanupService : IHostedService, IDisposable
{
    private readonly ILogger<RoomCleanupService> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private Timer? _timer;
    private const int CleanupIntervalMinutes = 30;
    private const int InactivityThresholdMinutes = 60;

    public RoomCleanupService(
        ILogger<RoomCleanupService> logger,
        IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Room Cleanup Service starting");
        
        // Run cleanup every 30 minutes
        _timer = new Timer(
            CleanupInactiveRooms,
            null,
            TimeSpan.Zero,  // Run immediately on startup
            TimeSpan.FromMinutes(CleanupIntervalMinutes));
        
        return Task.CompletedTask;
    }

    private async void CleanupInactiveRooms(object? state)
    {
        _logger.LogInformation("Starting room cleanup cycle");
        
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var tableStorageClient = scope.ServiceProvider.GetRequiredService<ITableStorageClient>();
            
            var cutoffTime = DateTime.UtcNow.AddMinutes(-InactivityThresholdMinutes);
            
            // Query all rooms and convert to list
            var allRooms = new List<RoomEntity>();
            await foreach (var room in tableStorageClient.QueryEntitiesAsync<RoomEntity>("Rooms"))
            {
                allRooms.Add(room);
            }
            
            var inactiveRooms = allRooms.Where(r => r.LastActivity < cutoffTime).ToList();
            
            _logger.LogInformation("Found {Count} inactive rooms to clean up", inactiveRooms.Count);
            
            foreach (var room in inactiveRooms)
            {
                try
                {
                    // Delete room entity
                    await tableStorageClient.DeleteEntityAsync("Rooms", room.PartitionKey, room.RowKey);
                    
                    // Delete associated game state if exists
                    try
                    {
                        await tableStorageClient.DeleteEntityAsync("GameStates", room.RoomCode, room.RoomCode);
                    }
                    catch (Exception ex)
                    {
                        // Game state might not exist, that's ok
                        _logger.LogDebug(ex, "No game state found for room {RoomCode}", room.RoomCode);
                    }
                    
                    _logger.LogInformation(
                        "Deleted inactive room {RoomCode}, last activity: {LastActivity}",
                        room.RoomCode,
                        room.LastActivity);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to delete inactive room {RoomCode}",
                        room.RoomCode);
                    // Continue with next room
                }
            }
            
            _logger.LogInformation("Room cleanup cycle completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during room cleanup cycle");
            // Don't throw - let the service continue
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Room Cleanup Service stopping");
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
