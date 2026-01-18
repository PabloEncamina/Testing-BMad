# Story 11.1: Creator-Only Game Start Control

Status: done

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a room creator,
I want to be the only person who can start the game,
so that invited players cannot start the game without my permission and I maintain control of the game flow.

## Acceptance Criteria

1. **Given** I am the room creator in the lobby
   **When** the room has 2-4 players
   **Then** I see an enabled "Start Game" button

2. **Given** I am an invited player (not creator) in the lobby
   **When** the room has 2-4 players
   **Then** I do NOT see a "Start Game" button
   **And** I see a message "Waiting for host to start the game..."

3. **Given** I am the room creator
   **When** there are fewer than 2 players in the room
   **Then** the "Start Game" button is disabled
   **And** I see a message "Need at least 2 players to start"

4. **Given** I am an invited player
   **When** I attempt to call the StartGame API directly (via DevTools or API client)
   **Then** the server rejects my request with an authorization error
   **And** I see an error message "Only the room creator can start the game"

5. **Given** the room creator starts the game
   **When** the game initialization completes
   **Then** all players (creator and invited) are redirected to the game view

## Tasks / Subtasks

- [x] Task 1: Fix creator identification in Lobby.razor (AC: #1, #2, #3)
  - [x] Update CheckIfCreator() method to properly compare CurrentPlayerName with room.CreatorName
  - [x] Ensure isCreator flag is set correctly on initial load and after RoomUpdated events
  - [x] Hide "Start Game" button for non-creators
  - [x] Show "Waiting for host..." message for non-creators

- [x] Task 2: Add server-side authorization in RoomService/GameService (AC: #4)
  - [x] Update StartGame methods to validate that the caller is the room creator
  - [x] Add creatorName parameter to StartGame methods
  - [x] Compare creatorName with room.CreatorName before allowing game initialization
  - [x] Throw UnauthorizedAccessException if non-creator attempts to start

- [x] Task 3: Update Lobby UI conditional rendering (AC: #1, #2, #3)
  - [x] Show "Start Game" button only when isCreator == true
  - [x] Show "Waiting for host..." message when isCreator == false
  - [x] Show "Need at least 2 players" when room.PlayerNames.Count < 2
  - [x] Ensure button states update correctly on real-time player joins/leaves

- [x] Task 4: Pass creator name from Lobby to StartGame handler (AC: #4, #5)
  - [x] Update StartGame() method in Lobby.razor.cs to pass CurrentPlayerName
  - [x] Update RoomService.UpdateRoomStatusAsync signature if needed
  - [x] Update GameService.InitializeGameAsync to validate creator authorization

## Dev Notes

### Current Implementation Issues

**Problem 1: isCreator Logic Incorrect**
The current `CheckIfCreator()` method in Lobby.razor has faulty logic:
```csharp
// Current (WRONG):
isCreator = room.PlayerNames.FirstOrDefault()?.Equals(room.CreatorName, StringComparison.OrdinalIgnoreCase) ?? false;
```
This checks if the **first player in the list** equals the creator, not if the **current user** is the creator.

**Fix Required:**
```csharp
if (room != null && !string.IsNullOrEmpty(CurrentPlayerName))
{
    isCreator = room.CreatorName.Equals(CurrentPlayerName, StringComparison.OrdinalIgnoreCase);
}
```

**Problem 2: No Server-Side Authorization**
The `StartGame()` method in Lobby.razor calls:
- `RoomService.UpdateRoomStatusAsync(RoomCode, RoomStatus.InProgress)`
- `GameService.InitializeGameAsync(RoomCode, room)`

Neither method validates that the caller is the room creator. Any player can trigger these via browser DevTools.

**Fix Required:**
Add authorization checks in both methods:
```csharp
public async Task<GameState> InitializeGameAsync(string roomCode, Room room, string requestingPlayerName)
{
    if (room.CreatorName != requestingPlayerName)
    {
        throw new UnauthorizedAccessException($"Only the room creator ({room.CreatorName}) can start the game");
    }
    // ... rest of initialization
}
```

### Relevant Files to Modify

1. **Features/Rooms/Lobby.razor** (lines 50-70, 113-142)
   - Update button conditional rendering
   - Fix CheckIfCreator() logic
   - Pass CurrentPlayerName to StartGame()

2. **Features/Rooms/RoomService.cs** (line ~112)
   - Add creatorName validation to UpdateRoomStatusAsync

3. **Features/Game/GameService.cs** (line ~72)
   - Add creatorName parameter and validation to InitializeGameAsync

4. **Features/Game/IGameService.cs**
   - Update interface signature for InitializeGameAsync

### Architecture Patterns

**Authorization Pattern:**
- Client-side: Hide UI elements based on role (UX improvement)
- Server-side: Validate authorization on every mutation (NFR27: "Client-side code contains no security-sensitive logic")
- Pattern used in RoomHub.cs for TriggerRevealAsync (line 134-162) - similar validation needed here

**SignalR Groups:**
- Room_{roomCode}_All: Used for broadcasting game start event
- Already implemented correctly in Lobby.razor (line 108)

**Error Handling:**
- Throw UnauthorizedAccessException for auth failures
- Catch in Lobby.razor and display user-friendly error message
- Log warning via ILogger (not error, since this is expected validation failure)

### Testing Standards

**Component Tests (bUnit):**
- Test isCreator flag is true when CurrentPlayerName == room.CreatorName
- Test isCreator flag is false when CurrentPlayerName != room.CreatorName
- Test "Start Game" button visibility based on isCreator flag
- Test "Waiting for host..." message shows for non-creators

**Service Tests (xUnit + Moq):**
- Mock Room with CreatorName = "Alice"
- Call InitializeGameAsync with requestingPlayerName = "Alice" → should succeed
- Call InitializeGameAsync with requestingPlayerName = "Bob" → should throw UnauthorizedAccessException
- Verify error is logged at Warning level

### References

- [Source: _bmad-output/planning-artifacts/architecture.md#Authorization]
  - "URL-based authorization: /play/{roomCode} = Player role, /spectate/{roomCode} = Spectator role, validated server-side"
  - Pattern: Server-side validation is mandatory (NFR27)

- [Source: src/NbaCardGame.Server/Features/Rooms/Lobby.razor#L113-142]
  - Current CheckIfCreator() implementation
  - StartGame() method signature

- [Source: src/NbaCardGame.Server/Features/Game/GameService.cs#L72]
  - InitializeGameAsync method
  - Current signature: `InitializeGameAsync(string roomCode, Room room)`
  - Needs additional parameter: `string requestingPlayerName`

- [Source: src/NbaCardGame.Server/Features/Rooms/RoomHub.cs#L134-162]
  - Example of creator validation pattern (TriggerRevealAsync)
  - Uses: `if (room.CreatorName != playerName) throw new InvalidOperationException(...)`

### Project Structure Notes

**Alignment with Vertical Slice Architecture:**
- Changes are isolated to Features/Rooms/ and Features/Game/ slices
- No shared authorization service needed (simple creator check)
- Services remain scoped to their feature boundaries

**SignalR Hub Pattern:**
- No changes needed to RoomHub.cs for this story
- Authorization happens in service layer (RoomService, GameService)
- Hub methods already broadcast correctly to Room_{code}_All group

**No Conflicts Detected:**
- Changes align with existing authorization patterns (see TriggerRevealAsync, StartNewRoundAsync)
- Follows server-side validation principle (NFR27)

## Dev Agent Record

### Agent Model Used

_To be filled by Dev agent_

### Debug Log References

_To be filled during implementation_

### Completion Notes List

_To be filled after implementation_

### File List

_To be updated during implementation:_
- [ ] Features/Rooms/Lobby.razor
- [ ] Features/Rooms/RoomService.cs
- [ ] Features/Game/GameService.cs
- [ ] Features/Game/IGameService.cs
- [ ] Tests/Features/Rooms/LobbyTests.cs (new)
- [ ] Tests/Features/Game/GameServiceTests.cs (updated)
