using Microsoft.Extensions.Logging;
using Moq;
using NbaCardGame.Server.Features.Rooms;
using NbaCardGame.Server.Features.Rooms.Models;
using NbaCardGame.Server.Shared.Models;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.AzureTables.TableEntities;
using Azure.Data.Tables;

namespace NbaCardGame.Tests.Features.Rooms;

public class RoomServiceAuthorizationTests
{
    private readonly Mock<ITableStorageClient> _mockTableStorage;
    private readonly Mock<ILogger<RoomService>> _mockLogger;
    private readonly RoomService _sut;

    public RoomServiceAuthorizationTests()
    {
        _mockTableStorage = new Mock<ITableStorageClient>();
        _mockLogger = new Mock<ILogger<RoomService>>();

        _sut = new RoomService(_mockTableStorage.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task UpdateRoomStatusAsync_ToInProgress_OnlyCreatorCanStart_ThrowsUnauthorizedAccessException_WhenNotCreator()
    {
        // Arrange
        var roomCode = "TEST123";
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var roomEntity = RoomEntity.FromRoom(room);
        _mockTableStorage.Setup(t => t.GetEntityAsync<RoomEntity>(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()))
            .ReturnsAsync(roomEntity);

        var requestingPlayerName = "Bob"; // Not the creator

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _sut.UpdateRoomStatusAsync(roomCode, RoomStatus.InProgress, requestingPlayerName)
        );

        Assert.Contains("Only the room creator", exception.Message);
        Assert.Contains("Alice", exception.Message);
    }

    [Fact]
    public async Task UpdateRoomStatusAsync_ToInProgress_CreatorCanStart_SucceedsWhenCreator()
    {
        // Arrange
        var roomCode = "TEST123";
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var roomEntity = RoomEntity.FromRoom(room);
        _mockTableStorage.Setup(t => t.GetEntityAsync<RoomEntity>(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()))
            .ReturnsAsync(roomEntity);

        var requestingPlayerName = "Alice"; // Is the creator

        // Act
        var result = await _sut.UpdateRoomStatusAsync(roomCode, RoomStatus.InProgress, requestingPlayerName);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(RoomStatus.InProgress, result.Status);
        
        _mockTableStorage.Verify(
            t => t.UpsertEntityAsync(
                It.IsAny<string>(),
                It.IsAny<ITableEntity>(),
                TableUpdateMode.Replace
            ),
            Times.Once
        );
    }

    [Theory]
    [InlineData("alice", "Alice")] // Case insensitive
    [InlineData("ALICE", "Alice")]
    [InlineData("Alice", "alice")]
    public async Task UpdateRoomStatusAsync_CaseInsensitiveCreatorCheck_Succeeds(string requestingName, string creatorName)
    {
        // Arrange
        var roomCode = "TEST123";
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = creatorName,
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var roomEntity = RoomEntity.FromRoom(room);
        _mockTableStorage.Setup(t => t.GetEntityAsync<RoomEntity>(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()))
            .ReturnsAsync(roomEntity);

        // Act & Assert - Should not throw
        var result = await _sut.UpdateRoomStatusAsync(roomCode, RoomStatus.InProgress, requestingName);
        Assert.NotNull(result);
        Assert.Equal(RoomStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task UpdateRoomStatusAsync_ToWaiting_NoAuthorizationRequired_SucceedsForAnyPlayer()
    {
        // Arrange - Changing status to Waiting should not require authorization
        var roomCode = "TEST123";
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.InProgress
        };

        var roomEntity = RoomEntity.FromRoom(room);
        _mockTableStorage.Setup(t => t.GetEntityAsync<RoomEntity>(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()))
            .ReturnsAsync(roomEntity);

        var requestingPlayerName = "Bob"; // Not creator, but should succeed

        // Act
        var result = await _sut.UpdateRoomStatusAsync(roomCode, RoomStatus.Waiting, requestingPlayerName);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(RoomStatus.Waiting, result.Status);
    }

    [Fact]
    public async Task UpdateRoomStatusAsync_WithoutRequestingPlayer_NoAuthorizationCheck_Succeeds()
    {
        // Arrange - When requestingPlayerName is null, no authorization check
        var roomCode = "TEST123";
        var room = new Room
        {
            RoomCode = roomCode,
            CreatorName = "Alice",
            PlayerNames = new List<string> { "Alice", "Bob" },
            SelectedStat = StatCategory.PPG,
            Status = RoomStatus.Waiting
        };

        var roomEntity = RoomEntity.FromRoom(room);
        _mockTableStorage.Setup(t => t.GetEntityAsync<RoomEntity>(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()))
            .ReturnsAsync(roomEntity);

        // Act - requestingPlayerName is null
        var result = await _sut.UpdateRoomStatusAsync(roomCode, RoomStatus.InProgress, null);

        // Assert - Should succeed without authorization check
        Assert.NotNull(result);
        Assert.Equal(RoomStatus.InProgress, result.Status);
    }
}
