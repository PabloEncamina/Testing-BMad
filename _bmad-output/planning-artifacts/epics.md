---
stepsCompleted: ["step-01-validate-prerequisites", "step-02-design-epics", "step-03-create-stories", "step-04-final-validation"]
inputDocuments: 
  - "e:\\Testing BMad\\_bmad-output\\planning-artifacts\\prd.md"
  - "e:\\Testing BMad\\_bmad-output\\planning-artifacts\\architecture.md"
  - "e:\\Testing BMad\\_bmad-output\\planning-artifacts\\ux-design-specification.md"
---

# Testing BMad - Epic Breakdown

## Overview

This document provides the complete epic and story breakdown for Testing BMad, decomposing the requirements from the PRD, UX Design, and Architecture into implementable stories.

## Requirements Inventory

### Functional Requirements

FR1: Any user can create a new game room
FR2: System generates a unique room code in NBA-XXXX format
FR3: Room creator can select the stat category for the round (PPG, RPG, APG, SPG, 3PM, FG%)
FR4: Players can join an existing room using a room code
FR5: Room creator can start the game when 2-4 players have joined
FR6: Players can create a new round with the same players after game completion ("Play Again")
FR7: System closes inactive rooms after timeout period
FR8: Players can join a room by entering their name (no account required)
FR9: Players can see the list of all players in the room
FR10: Players can see the current status of each player (ready, in-turn, waiting)
FR11: System automatically assigns turn order when game starts
FR12: Disconnected players can reconnect and resume their position in the game
FR13: System pauses game when a player disconnects
FR14: System continues or ends game if disconnected player doesn't reconnect within timeout
FR15: Each player receives a random NBA player card at game start
FR16: Cards display player name, photo, and the active stat value
FR17: Players can view their current card at any time
FR18: Players can draw a new card from the deck during their turn (Phase 1)
FR19: Players can keep their current card or change it during Phase 1
FR20: Each player has exactly 3 opportunities to change cards in Phase 1
FR21: System tracks remaining card changes for each player
FR22: Game progresses through 3 distinct phases (Card Changes, Steal, Final Draw)
FR23: Phase 1 (Card Changes): Each player takes turns changing cards up to 3 times
FR24: Phase 2 (Steal): Each player can force-trade their card with the next player in turn order
FR25: Players in Phase 2 cannot refuse a steal
FR26: Phase 3 (Final Draw): The last player in turn order draws an additional card
FR27: The final player's additional card stats are added to their current card stats
FR28: System automatically calculates winner based on highest stat value
FR29: System identifies and displays the player with the lowest stat (eliminated player)
FR30: All players see whose turn it is at all times
FR31: All players see which phase the game is currently in
FR32: All players see the active stat for the round
FR33: System synchronizes all player actions in real-time to all participants
FR34: System persists game state to handle reconnections
FR35: System validates player actions based on current game state and rules
FR36: Spectators can join a room using the spectator URL with room code
FR37: Spectators can view all players' cards in real-time
FR38: Spectators can see the current game phase and turn order
FR39: Spectators can see the active stat for the round
FR40: Spectator view updates in real-time as game progresses
FR41: Spectator view is optimized for streaming/OBS capture
FR42: Multiple spectators can watch the same game simultaneously
FR43: Players see clear visual indicators for whose turn it is
FR44: Players see clear indicators for available actions (change card, keep, steal)
FR45: Players see remaining card changes during Phase 1
FR46: System displays card reveal animations when cards change
FR47: System displays visual feedback when steals occur
FR48: System displays final results with winner and eliminated player highlighted
FR49: All views are responsive and work on mobile and desktop devices
FR50: Player view is optimized for mobile touch interactions
FR51: Card displays include player photo and highlighted stat value
FR52: System provides visual feedback for all player actions (changing, keeping, stealing)

### Non-Functional Requirements

NFR1: User actions (card change, keep, steal) process and sync to all clients within 2 seconds
NFR2: Initial page load completes in under 3 seconds on standard broadband connections
NFR3: SignalR connection establishment completes within 1 second after page load
NFR4: Spectator view updates propagate to all spectators within 1 second of player actions
NFR5: Card reveal and flip animations maintain 30fps on target devices
NFR6: UI remains responsive during animations (no blocking operations)
NFR7: Game state changes (turn progression, card changes, steals) synchronize across all connected clients within 500ms
NFR8: Turn indicator updates appear simultaneously (within 500ms variance) across all player views
NFR9: SignalR WebSocket connections remain stable for the duration of a 5-minute game round
NFR10: System automatically attempts reconnection within 5 seconds of connection loss
NFR11: Game state restoration after reconnection completes within 2 seconds
NFR12: System supports up to 10 simultaneous game rooms
NFR13: Each room supports 2-4 players plus unlimited spectators
NFR14: System maintains performance targets (NFR1-NFR11) at full capacity (10 rooms, 40 players, 20 spectators)
NFR15: Azure deployment remains within small-scale tier costs (< $50/month) at target capacity
NFR16: Application memory footprint supports deployment on Azure App Service Basic tier
NFR17: Architecture supports scaling to 20 concurrent rooms with configuration changes only (no code changes)
NFR18: Game state data is scoped to room codes (no cross-room data leakage)
NFR19: Room codes use sufficient entropy to prevent guessing (minimum 4-digit code = 10,000 combinations)
NFR20: Inactive rooms and associated data are purged after 1 hour of inactivity
NFR21: Only users with valid room codes can join a game room
NFR22: Spectator access requires knowing the room code (no public room listing)
NFR23: System collects only essential data (player names, game state) with no PII storage
NFR24: No persistent user accounts or authentication data stored
NFR25: Session data is temporary and deleted when room closes
NFR26: Open source code contains no secrets, API keys, or credentials (Azure credentials managed via environment variables)
NFR27: Client-side code contains no security-sensitive logic (validation on server)
NFR28: System maintains 95% uptime during MVP testing period
NFR29: Planned maintenance windows announced to users (GitHub README)
NFR30: Single player disconnect pauses game (allows reconnection) for 30 seconds
NFR31: System gracefully handles player timeout (game can continue or end based on player count)
NFR32: Spectator disconnects do not impact game state or other participants
NFR33: Game state persists correctly across all phases (no state corruption)
NFR34: Card deck randomization ensures fair distribution (no duplicate cards to different players)
NFR35: Winner calculation is deterministic and correct based on selected stat
NFR36: Full functionality on Chrome, Edge, Opera (Chromium-based, last 2 versions)
NFR37: Full functionality on iOS Safari (mobile, iOS 14+)
NFR38: Graceful degradation on unsupported browsers (clear message, no crashes)
NFR39: Player view is fully functional on mobile devices (minimum 320px width)
NFR40: Spectator view is fully functional on desktop browsers (minimum 1024px width recommended)
NFR41: Touch interactions work correctly on iOS and Android devices
NFR42: Spectator view renders correctly when captured by OBS (16:9 aspect ratio recommended)
NFR43: No visual artifacts or layout issues in OBS capture

### Additional Requirements

#### Architecture Requirements:

- Vertical Slice Architecture (VSA): Features organized in self-contained slices (Features/Rooms/, Features/Game/, Features/Spectator/)
- Blazor Server with SignalR: Real-time communication using SignalR WebSocket transport
- Azure Data Tables: Entity-per-room with JSON serialized game state (PartitionKey: RoomCode, RowKey: "GameState")
- System.Text.Json with source generators: High-performance serialization for game state and SignalR messages
- Stateless library: State machine for game phase transitions (CardChanges → Steal → FinalDraw → Completed)
- Scoped DI services: GameStateService injected per circuit, state persists during Blazor Server session
- IHostedService background cleanup: Scans Azure Tables every 30 minutes for expired rooms (LastActivity > 1 hour)
- SignalR groups pattern: Room_{code}_Players, Room_{code}_Spectators, Room_{code}_All for targeted broadcasting
- URL-based authorization: /play/{roomCode} = Player role, /spectate/{roomCode} = Spectator role, validated server-side
- bUnit + xUnit + Moq testing: Component tests mirror source structure (tests/Features/Game/PlayerViewTests.cs)
- Application Insights logging: Structured logging with ILogger, telemetry for SignalR connection events
- GitHub Actions CI/CD: Build → Test → Deploy to Azure App Service on push to main
- User Secrets (dev) + Azure App Service Configuration (prod): Git-safe secrets management
- Smart/dumb components: Smart components in Features/ inject services, dumb components in Shared/ accept only @Parameters
- Blazor CSS Isolation + Bootstrap 5: Component-scoped CSS (Component.razor.css) + global styles (app.css)

#### UX Design Requirements:

- Asymmetric information architecture: Spectators see all cards from Phase 1, players see only their own card
- Mobile privacy UI: Card hidden by default with blur, tap-hold to reveal privately with haptic feedback
- Omniscient spectator view: All cards visible with stats highlighted, real-time ranking, OBS-compatible layout (16:9 aspect ratio)
- Controlled reveal experience: Creator-triggered "Prepare Reveal" button, 3-2-1 countdown, progressive animation (last → first place)
- Attribution balance feedback: Winner sees "Great decision!" message, loser sees neutral "This round goes to [Winner]" (no negative highlight)
- Effortless stat visibility: Active stat (PPG/RPG/etc) is most prominent visual element in both player and spectator views
- Turn order clarity: "Now playing: [Javi]" with pulse animation, "Next: [Miguel]" visible for anticipation
- One-hand mobile UX: Large touch targets in thumb zone, tap-hold interactions, portrait-optimized layout
- Safety confirmations: Steal action requires explicit "¿Robar carta de [Player]?" confirmation, no confirmation for card changes (reversible with remaining changes)
- Replay momentum: "Play Again" button prominent post-reveal, setup completes in <30 seconds, clean slate (no handicaps or advantages)

### FR Coverage Map

FR1 → Epic 2: Room creation
FR2 → Epic 2: Unique NBA-XXXX code generation
FR3 → Epic 2: Stat category selection
FR4 → Epic 2: Join room by code
FR5 → Epic 2: Start game (2-4 players)
FR6 → Epic 8: "Play Again" functionality
FR7 → Epic 8: Auto-close inactive rooms
FR8 → Epic 2: Join with name (no account)
FR9 → Epic 2: See player list
FR10 → Epic 2: See player status (ready/in-turn/waiting)
FR11 → Epic 3: Auto-assign turn order
FR12 → Epic 9: Reconnect & resume position
FR13 → Epic 9: Pause game on disconnect
FR14 → Epic 9: Handle timeout/continue game
FR15 → Epic 4: Random NBA card at start
FR16 → Epic 4: Card display (name, photo, stat)
FR17 → Epic 4: View current card anytime
FR18 → Epic 4: Draw new card (Phase 1)
FR19 → Epic 4: Keep or change card
FR20 → Epic 4: Exactly 3 card changes
FR21 → Epic 4: Track remaining changes
FR22 → Epic 3: 3 distinct phases
FR23 → Epic 3: Phase 1 (Card Changes)
FR24 → Epic 6: Phase 2 (Steal)
FR25 → Epic 6: Cannot refuse steal
FR26 → Epic 3: Phase 3 (Final Draw)
FR27 → Epic 3: Add final card stats
FR28 → Epic 7: Calculate winner (highest stat)
FR29 → Epic 7: Identify eliminated player (lowest stat)
FR30 → Epic 3: See whose turn (all players)
FR31 → Epic 3: See current phase (all players)
FR32 → Epic 3: See active stat (all players)
FR33 → Epic 3: Real-time sync of actions
FR34 → Epic 3: Persist game state
FR35 → Epic 3: Validate actions based on state
FR36 → Epic 5: Spectator join via URL
FR37 → Epic 5: Spectator sees all cards
FR38 → Epic 5: Spectator sees phase & turn
FR39 → Epic 5: Spectator sees active stat
FR40 → Epic 5: Spectator updates real-time
FR41 → Epic 5: OBS-optimized view
FR42 → Epic 5: Multiple spectators
FR43 → Epic 4: Visual turn indicators
FR44 → Epic 4: Available actions indicators
FR45 → Epic 4: Remaining changes visible
FR46 → Epic 4: Card reveal animations
FR47 → Epic 6: Steal visual feedback
FR48 → Epic 7: Final results with winner highlight
FR49 → Epic 10: Responsive (mobile + desktop)
FR50 → Epic 10: Mobile touch optimization
FR51 → Epic 4: Card display with photo + stat
FR52 → Epic 4: Visual feedback for all actions

## Epic List

### Epic 1: Project Foundation & NBA Data Setup
Developers can initialize the Blazor Server project with VSA structure, load NBA player data, and have a working local development environment with testing infrastructure.
**FRs covered:** None directly (enabler epic for all features)
**Architecture covered:** VSA structure, Blazor Server + SignalR setup, Azure Data Tables client, bUnit testing, System.Text.Json serialization, Application Insights, NBA player data seeding

### Epic 2: Room Creation & Joining
Content creators can create game rooms with unique codes and stat selection; players can join rooms by code without registration; all participants see the lobby with player list and readiness status.
**FRs covered:** FR1, FR2, FR3, FR4, FR5, FR8, FR9, FR10

### Epic 3: Core Game State & Phase Management
Players experience a complete 3-phase game flow with turn-based progression, automatic phase transitions, and game state persistence for reconnection scenarios.
**FRs covered:** FR11, FR22, FR23, FR24, FR25, FR26, FR27, FR28, FR29, FR30, FR31, FR32, FR33, FR34, FR35

### Epic 4: Card Deck & Player Actions
Players can draw random NBA cards, view their own card privately (tap-hold on mobile), change cards up to 3 times in Phase 1, keep cards, and see visual feedback for all actions.
**FRs covered:** FR15, FR16, FR17, FR18, FR19, FR20, FR21, FR43, FR44, FR45, FR46, FR51, FR52

### Epic 5: Spectator View & Omniscient UI
Spectators (stream viewers/YouTube audience) can join via /spectate/{code} URL, see ALL players' cards in real-time, view current phase and turn order, and access an OBS-compatible 16:9 layout that updates live.
**FRs covered:** FR36, FR37, FR38, FR39, FR40, FR41, FR42

### Epic 6: Steal Phase & Final Draw
Players can force-trade cards with the next player in Phase 2 (with confirmation), and the final player draws an additional card with stats added to their current card in Phase 3.
**FRs covered:** FR24, FR25, FR47

### Epic 7: Controlled Reveal & Winner Announcement
Content creators can trigger the final reveal with a "Prepare Reveal" button, players see a 3-2-1 countdown, cards are revealed progressively (last place → first place), winner is celebrated with confetti, and results show attribution-balanced feedback (winner=skill, loser=luck).
**FRs covered:** FR28, FR29, FR48

### Epic 8: Play Again & Room Lifecycle
Players can immediately start a new round with the same participants (<30s setup), maintaining room state; inactive rooms are automatically cleaned up after 1 hour.
**FRs covered:** FR6, FR7

### Epic 9: Reconnection & Resilience
Disconnected players can reconnect within 30 seconds and resume their position with game state fully restored; spectators can disconnect/reconnect without affecting gameplay.
**FRs covered:** FR12, FR13, FR14

### Epic 10: Responsive Design & Cross-Device UX
All views (player & spectator) work seamlessly on mobile (320px+), tablet, and desktop with touch and mouse interactions; mobile player view is optimized for one-hand use with privacy features.
**FRs covered:** FR49, FR50

---

## Epic 1: Project Foundation & NBA Data Setup

Developers can initialize the Blazor Server project with VSA structure, load NBA player data, and have a working local development environment with testing infrastructure.

### Story 1.1: Initialize Blazor Server Solution with VSA Structure

As a developer,
I want to initialize a Blazor Server solution with Vertical Slice Architecture structure,
So that I have a foundation for building features as self-contained slices.

**Acceptance Criteria:**

**Given** a clean development environment with .NET 8+ SDK installed
**When** I run the project initialization commands
**Then** a solution file (NbaCardGame.sln) is created with NbaCardGame.Server project
**And** the Features/ folder exists with Rooms/, Game/, and Spectator/ subdirectories
**And** the Shared/Components/ and Shared/Models/ folders exist
**And** the Data/AzureTables/ and Data/NbaPlayerData/ folders exist
**And** the project builds successfully with `dotnet build`
**And** the project runs locally with `dotnet run` and displays default Blazor page

### Story 1.2: Configure Azure Data Tables Client & Connection

As a developer,
I want Azure Data Tables SDK configured with connection string management,
So that I can persist game state and room data to Azure Tables.

**Acceptance Criteria:**

**Given** the Blazor Server project is initialized
**When** I add the Azure.Data.Tables NuGet package (version 12.9.0+)
**Then** the package is referenced in the .csproj file
**And** IConfiguration reads connection string from User Secrets (dev) and Azure App Service settings (prod)
**And** a TableStorageClient wrapper class exists in Data/AzureTables/
**And** the TableStorageClient can connect to local Azurite storage emulator
**And** connection string key is "Azure:TableStorage:ConnectionString"
**And** no connection string is hardcoded in source code (NFR26 compliance)

### Story 1.3: Setup Testing Infrastructure (bUnit + xUnit + Moq)

As a developer,
I want bUnit, xUnit, and Moq configured in a test project,
So that I can write component tests and service unit tests.

**Acceptance Criteria:**

**Given** the main project exists
**When** I create the test project (NbaCardGame.Tests)
**Then** the test project is added to the solution
**And** bUnit package (version 1.29.4+) is installed
**And** xUnit package (version 2.6.0+) is installed
**And** Moq package (version 4.20.0+) is installed
**And** the test project references the main project
**And** tests/ folder mirrors Features/ structure (tests/Features/Rooms/, tests/Features/Game/, etc.)
**And** a sample TestContext test runs successfully with `dotnet test`

### Story 1.4: Load and Seed NBA Player Data

As a developer,
I want NBA player data (50-100 players with stats) loaded and available,
So that the game can use real NBA player cards.

**Acceptance Criteria:**

**Given** the project structure is initialized
**When** I add nba-players.json to Data/NbaPlayerData/ folder
**Then** the JSON file contains at least 50 NBA players with fields: name, photoUrl, ppg, rpg, apg, spg, threePM, fgPercent
**And** an NbaPlayersSeeder service loads the JSON on application startup
**And** NbaCard.cs model exists in Shared/Models/ with properties matching JSON structure
**And** System.Text.Json deserializes the data successfully
**And** the seeder logs "Loaded {count} NBA players" via ILogger
**And** data is stored in memory (no database persistence for player data)

### Story 1.5: Configure Application Insights Logging

As a developer,
I want Application Insights configured for telemetry and structured logging,
So that I can monitor performance and debug issues in production.

**Acceptance Criteria:**

**Given** the project is running
**When** I add Microsoft.ApplicationInsights.AspNetCore package (version 2.22.0+)
**Then** Application Insights is configured in Program.cs
**And** instrumentation key is read from configuration: "ApplicationInsights:InstrumentationKey"
**And** ILogger is injected into services and logs to Application Insights in production
**And** console logging is enabled in development environment
**And** startup logs include "Application Insights configured" message
**And** no instrumentation key is hardcoded in source code

---

## Epic 2: Room Creation & Joining

Content creators can create game rooms with unique codes and stat selection; players can join rooms by code without registration; all participants see the lobby with player list and readiness status.

### Story 2.1: Create Room Entity & Service

As a developer,
I want a Room entity and RoomService for managing game rooms,
So that rooms can be created, stored, and retrieved from Azure Tables.

**Acceptance Criteria:**

**Given** Azure Data Tables client is configured
**When** I create the Room.cs model in Features/Rooms/Models/
**Then** the model includes properties: RoomCode (string), CreatedBy (string), SelectedStat (enum), Players (List<Player>), Status (enum: Waiting, InProgress, Completed), CreatedAt (DateTime), LastActivity (DateTime)
**And** RoomEntity.cs in Data/AzureTables/TableEntities/ inherits from ITableEntity with PartitionKey = RoomCode, RowKey = "RoomMetadata"
**And** IRoomService interface exists in Features/Rooms/ with methods: CreateRoomAsync(), GetRoomAsync(roomCode), UpdateRoomAsync(room)
**And** RoomService.cs implements the interface using TableStorageClient
**And** RoomService is registered as Scoped in Program.cs DI container
**And** room data serializes to JSON using System.Text.Json with camelCase naming

### Story 2.2: Generate Unique NBA-XXXX Room Codes

As a developer,
I want room codes generated in NBA-XXXX format with collision handling,
So that each room has a unique, memorable identifier.

**Acceptance Criteria:**

**Given** RoomService exists
**When** CreateRoomAsync() is called
**Then** a 4-digit numeric code is generated using Random.Shared.Next(0, 10000).ToString("D4")
**And** the code is formatted as "NBA-{code}" (e.g., "NBA-0042", "NBA-1234")
**And** if the code already exists in Azure Tables, a new code is generated (collision handling)
**And** the method retries up to 10 times before throwing RoomCodeGenerationException
**And** an internal GUID is also stored for actual data integrity (room code for UX only)
**And** RoomCode.cs value object exists in Features/Rooms/Models/ with validation logic

### Story 2.3: Create Room Page with Stat Selection

As a content creator,
I want to create a game room and select the winning stat category,
So that I can start a game session with custom rules.

**Acceptance Criteria:**

**Given** I navigate to the home page
**When** I click the "Create Room" button
**Then** CreateRoom.razor page is displayed in Features/Rooms/
**And** I see a dropdown with stat options: "Points Per Game (PPG)", "Rebounds Per Game (RPG)", "Assists Per Game (APG)", "Steals Per Game (SPG)", "3-Pointers Made (3PM)", "Field Goal % (FG%)"
**And** I enter my creator name in an input field (required, max 20 characters)
**And** when I click "Create Room", RoomService.CreateRoomAsync() is called
**And** the room code is displayed prominently: "Room Code: NBA-XXXX"
**And** I am redirected to the room lobby page (/room/{roomCode})
**And** the page loads in under 3 seconds (NFR2)
**And** CreateRoom.razor.css uses Blazor CSS Isolation for component-specific styles

### Story 2.4: Join Room by Code (No Registration)

As a player,
I want to join a game room by entering a room code and my name,
So that I can participate without creating an account.

**Acceptance Criteria:**

**Given** I have a room code (e.g., NBA-1234)
**When** I navigate to the join page or home page
**Then** JoinRoom.razor page is displayed in Features/Rooms/
**And** I see an input field for room code with auto-focus and placeholder "NBA-XXXX"
**And** I see an input field for player name (required, max 20 characters)
**And** when I click "Join Room", RoomService.GetRoomAsync(roomCode) validates the code exists
**And** if the room doesn't exist, I see error message "Room not found. Please check the code."
**And** if the room is full (4 players), I see error message "Room is full. Maximum 4 players."
**And** if the room is InProgress or Completed, I see error message "Game already started. Cannot join."
**And** if validation passes, I am added to the room's Players list and redirected to /room/{roomCode}
**And** no authentication or registration is required (NFR23, NFR24)

### Story 2.5: Room Lobby with Player List and Status

As a participant (creator or player),
I want to see all players in the lobby with their readiness status,
So that I know who is in the room before starting the game.

**Acceptance Criteria:**

**Given** I am in a room lobby (/room/{roomCode})
**When** the RoomLobby.razor component renders in Features/Rooms/
**Then** I see the room code displayed prominently at the top
**And** I see the selected stat category (e.g., "Winning Stat: Points Per Game")
**And** I see a list of all players currently in the room with their names
**And** each player shows status indicator: "Ready" (green) or "Waiting" (yellow)
**And** the room creator sees a "Start Game" button (disabled if less than 2 players, enabled for 2-4 players)
**And** non-creator players see "Waiting for host to start game..." message
**And** when a new player joins, the player list updates in real-time via SignalR for all participants
**And** player count is displayed: "Players: 2/4"
**And** if I am the creator and click "Start Game" with 2-4 players, the game transitions to InProgress status

---

## Epic 3: Core Game State & Phase Management

Players experience a complete 3-phase game flow with turn-based progression, automatic phase transitions, and game state persistence for reconnection scenarios.

### Story 3.1: Create Game State Model & SignalR Hub

As a developer,
I want a GameState model and GameHub for real-time game communication,
So that game state can be managed and synchronized across all clients.

**Acceptance Criteria:**

**Given** the project has SignalR configured
**When** I create GameState.cs in Features/Game/Models/
**Then** the model includes properties: RoomCode, CurrentPhase (enum: CardChanges, Steal, FinalDraw, Completed), CurrentTurnPlayerId, TurnOrder (List<string>), Players (List<Player> with Card, RemainingChanges, IsEliminated), SelectedStat (enum), CreatedAt, LastActivity
**And** GameStateEntity.cs in Data/AzureTables/TableEntities/ with PartitionKey = RoomCode, RowKey = "GameState"
**And** GameHub.cs exists in Features/Game/ inheriting from Hub
**And** GameHub has methods: JoinRoomAsync(roomCode, playerName, role), ExecuteActionAsync(roomCode, action), LeaveRoomAsync(roomCode)
**And** GameHub is registered in Program.cs with app.MapHub<GameHub>("/hubs/game")
**And** PlayerRole enum exists with values: Player, Spectator

### Story 3.2: Implement Stateless State Machine for Phase Transitions

As a developer,
I want game phase transitions managed by Stateless library,
So that phase changes are validated and state corruption is prevented.

**Acceptance Criteria:**

**Given** Stateless NuGet package (version 5.16.0+) is installed
**When** I create GameStateMachine.cs in Features/Game/
**Then** the state machine is configured with states: CardChanges, Steal, FinalDraw, Completed
**And** trigger AllPlayersFinishedChanges transitions from CardChanges to Steal
**And** trigger StealPhaseComplete transitions from Steal to FinalDraw
**And** trigger FinalDrawComplete transitions from FinalDraw to Completed
**And** guards prevent invalid transitions (e.g., cannot skip from CardChanges to FinalDraw)
**And** OnEntry actions log phase transitions via ILogger
**And** the state machine is injected into GameStateService as a dependency
**And** state machine configuration is testable with GameStateMachineTests.cs

### Story 3.3: Auto-Assign Turn Order and Initialize Game

As a system,
I want to automatically assign turn order when a game starts,
So that players know the sequence of play without manual configuration.

**Acceptance Criteria:**

**Given** a room with 2-4 players in Waiting status
**When** the room creator clicks "Start Game"
**Then** GameStateService.InitializeGameAsync(roomCode) is called
**And** turn order is randomly shuffled using Random.Shared.Shuffle()
**And** CurrentPhase is set to CardChanges
**And** CurrentTurnPlayerId is set to the first player in TurnOrder
**And** each player's RemainingChanges is initialized to 3
**And** GameState is persisted to Azure Tables
**And** GameHub broadcasts "ReceiveGameStateUpdate" to Room_{roomCode}_All SignalR group
**And** all players and spectators receive the initial game state within 500ms (NFR7)

### Story 3.4: Display Turn Order, Phase, and Active Stat for All Players

As a player,
I want to see whose turn it is, the current phase, and the active stat,
So that I understand the game state without confusion.

**Acceptance Criteria:**

**Given** I am in an active game
**When** PlayerView.razor component renders in Features/Game/
**Then** I see the active stat displayed prominently at the top (e.g., "Active Stat: Points Per Game (PPG)")
**And** I see the current phase indicator (e.g., "Phase 1: Card Changes")
**And** I see "Now Playing: [PlayerName]" with a pulse animation for the current turn player
**And** I see "Next: [PlayerName]" showing the upcoming turn
**And** if it is my turn, the indicator highlights in green with text "Your Turn!"
**And** if it is not my turn, the indicator is neutral gray with text "Waiting for [PlayerName]"
**And** TurnIndicator.razor dumb component in Shared/Components/ accepts @Parameters for currentPlayer and displays the UI
**And** PhaseIndicator.razor dumb component in Shared/Components/ accepts @Parameters for currentPhase and displays the UI

### Story 3.5: Persist Game State to Azure Tables

As a system,
I want game state persisted to Azure Tables on every mutation,
So that players can reconnect and resume after disconnections.

**Acceptance Criteria:**

**Given** GameStateService exists with ITableStorageClient dependency
**When** any game state change occurs (card change, steal, phase transition)
**Then** GameStateService.UpdateStateAsync(gameState) is called
**And** the gameState is serialized to JSON using System.Text.Json with camelCase naming
**And** GameStateEntity is upserted to Azure Tables with ETag optimistic concurrency
**And** if ETag conflict occurs (concurrent modification), the operation retries up to 3 times
**And** LastActivity timestamp is updated on every save
**And** the save operation completes within 500ms to meet NFR7 synchronization requirement
**And** ILogger logs "Game state persisted for room {RoomCode}" at Information level

### Story 3.6: Real-Time Game State Synchronization via SignalR

As a player,
I want game state changes to appear instantly for all participants,
So that everyone sees the same game state in real-time.

**Acceptance Criteria:**

**Given** multiple clients are connected to GameHub for the same room
**When** GameStateService raises the StateChanged event
**Then** GameHub broadcasts "ReceiveGameStateUpdate" to SignalR group Room_{roomCode}_All
**And** all connected players receive the update within 500ms (NFR7)
**And** PlayerView.razor components listen to hubConnection.On<GameState>("ReceiveGameStateUpdate", callback)
**And** when the callback is invoked, components update their local state and call StateHasChanged()
**And** turn indicator, phase indicator, and player list update without page refresh
**And** if a player performs an action out of turn, the server rejects it with InvalidGameActionException
**And** WebSocket transport is used by default with fallback to Server-Sent Events and Long Polling

---

## Epic 4: Card Deck & Player Actions

Players can draw random NBA cards, view their own card privately (tap-hold on mobile), change cards up to 3 times in Phase 1, keep cards, and see visual feedback for all actions.

### Story 4.1: Create Card Deck Service with Shuffle & Draw Logic

As a developer,
I want a CardDeckService that manages deck shuffling and card drawing,
So that players receive random cards without duplicates within the same game.

**Acceptance Criteria:**

**Given** NBA player data is seeded (from Epic 1, Story 1.4)
**When** I create ICardDeckService interface and CardDeckService.cs in Features/Game/
**Then** the service has method ShuffleDeck() that returns a shuffled List<NbaCard>
**And** the shuffle uses Random.Shared.Shuffle() for randomization
**And** the service has method DrawCard(List<NbaCard> deck) that removes and returns the first card
**And** if deck is empty, DrawCard() throws DeckEmptyException
**And** InitializeGameAsync() creates a shuffled deck and stores it in GameState.DeckRemaining
**And** no duplicate cards are dealt to different players in the same game (NFR34)
**And** CardDeckService is registered as Scoped in Program.cs DI container

### Story 4.2: Display Player Card with Privacy UI (Tap-Hold Reveal)

As a player,
I want to view my card privately with tap-hold interaction on mobile,
So that other players in the same physical location cannot see my card accidentally.

**Acceptance Criteria:**

**Given** I am in an active game and have been dealt a card
**When** PlayerView.razor displays my card section
**Then** by default, the card is blurred with overlay text "Tap & Hold to View"
**And** CardDisplay.razor dumb component in Shared/Components/ accepts @Parameters: Card, IsRevealed, OnRevealStart, OnRevealEnd
**And** on mobile (touch device), when I tap and hold for 300ms, the card reveals with haptic feedback
**And** when I release, the card blurs again immediately
**And** on desktop, when I click and hold, the card reveals (no haptic)
**And** the card displays: player name, photo (if available, else placeholder), and the active stat value highlighted in large font
**And** the stat label shows the full name (e.g., "Points Per Game: 27.2")
**And** CardDisplay.razor.css uses blur filter and CSS transitions for smooth reveal/hide

### Story 4.3: Change Card Action (Phase 1)

As a player,
I want to change my current card during Phase 1,
So that I can improve my chances of winning by drawing a better card.

**Acceptance Criteria:**

**Given** it is my turn in Phase 1 (CardChanges phase) and I have remaining changes > 0
**When** I click the "Change Card" button in PlayerView.razor
**Then** GameHub.ExecuteActionAsync(roomCode, ChangeCardAction) is invoked
**And** the server validates: it is my turn, phase is CardChanges, and I have RemainingChanges > 0
**And** if validation fails, InvalidGameActionException is thrown and displayed as error message
**And** if validation passes, CardDeckService.DrawCard() is called to get a new card
**And** my old card is added back to the bottom of the deck (DeckRemaining)
**And** my Player.CurrentCard is updated to the new card
**And** my Player.RemainingChanges is decremented by 1
**And** GameState is persisted to Azure Tables
**And** "ReceiveGameStateUpdate" is broadcast to all players and spectators
**And** my card display updates with the new card within 500ms (NFR7)

### Story 4.4: Keep Card Action (Phase 1)

As a player,
I want to keep my current card and end my turn,
So that I can lock in a good card without using all my changes.

**Acceptance Criteria:**

**Given** it is my turn in Phase 1 (CardChanges phase)
**When** I click the "Keep This Card" button in PlayerView.razor
**Then** GameHub.ExecuteActionAsync(roomCode, KeepCardAction) is invoked
**And** the server validates: it is my turn and phase is CardChanges
**And** if validation passes, my Player.RemainingChanges is set to 0 (no more changes allowed)
**And** the turn advances to the next player in TurnOrder
**And** if all players have finished their changes (RemainingChanges = 0 for all), phase transitions to Steal via GameStateMachine
**And** GameState is persisted to Azure Tables
**And** "ReceiveGameStateUpdate" is broadcast to all participants
**And** the next player sees "Your Turn!" indicator within 500ms (NFR7)

### Story 4.5: Track and Display Remaining Card Changes

As a player,
I want to see how many card changes I have left,
So that I can plan my strategy during Phase 1.

**Acceptance Criteria:**

**Given** I am in Phase 1 (CardChanges) and it is my turn
**When** PlayerView.razor renders my game UI
**Then** I see a clear indicator: "Changes Remaining: X/3" where X is my current RemainingChanges
**And** the indicator uses color coding: 3 = green, 2 = yellow, 1 = orange, 0 = gray
**And** when RemainingChanges = 0, the "Change Card" button is disabled and shows "No Changes Left"
**And** the "Keep This Card" button is always enabled during my turn in Phase 1
**And** the indicator updates immediately after each card change action
**And** other players see my remaining changes in the player list (optional transparency)

### Story 4.6: Card Reveal Animations and Visual Feedback

As a player,
I want to see smooth animations when cards change and actions occur,
So that the game feels polished and I can follow what's happening.

**Acceptance Criteria:**

**Given** I perform a card change action
**When** the new card is dealt
**Then** CardDisplay.razor shows a flip animation (CSS transform rotateY)
**And** the animation duration is 400ms and maintains 30fps on mobile (NFR5)
**And** the old card flips out and the new card flips in seamlessly
**And** during the animation, UI remains responsive and does not block (NFR6)
**And** when I keep a card, a subtle green checkmark animation appears over the card for 1 second
**And** when another player changes their card, I see a generic "Player [Name] changed their card" notification (no card details visible to me)
**And** all animations use CSS transitions and transforms (hardware accelerated)
**And** animations can be disabled via a "Reduce Motion" setting (accessibility)

---

## Epic 5: Spectator View & Omniscient UI

Spectators (stream viewers/YouTube audience) can join via /spectate/{code} URL, see ALL players' cards in real-time, view current phase and turn order, and access an OBS-compatible 16:9 layout that updates live.

### Story 5.1: URL-Based Authorization (Player vs Spectator Routes)

As a system,
I want to distinguish players from spectators based on URL route,
So that spectators see all cards while players see only their own card.

**Acceptance Criteria:**

**Given** routing is configured in Program.cs
**When** a user navigates to /play/{roomCode}
**Then** they are assigned PlayerRole.Player in their SignalR connection metadata
**And** PlayerView.razor component renders showing only their own card
**And** when a user navigates to /spectate/{roomCode}
**Then** they are assigned PlayerRole.Spectator in their SignalR connection metadata
**And** SpectatorView.razor component renders in Features/Spectator/ showing all players' cards
**And** GameHub validates role on every method call (ExecuteActionAsync requires PlayerRole.Player)
**And** spectators attempting to execute actions receive UnauthorizedAccessException
**And** no client-side logic determines authorization (all validation server-side, NFR27)

### Story 5.2: Spectator View with All Cards Visible

As a spectator (stream viewer),
I want to see all players' cards in real-time,
So that I can enjoy the dramatic irony of knowing information players don't have.

**Acceptance Criteria:**

**Given** I navigate to /spectate/{roomCode}
**When** SpectatorView.razor renders
**Then** I see all players displayed in a grid layout (2x2 for 4 players, 1x2 for 2 players, etc.)
**And** each player card shows: player name, their current card (name, photo, active stat value), and remaining changes indicator
**And** all cards are visible without blur or privacy filters (omniscient view)
**And** the active stat is displayed prominently at the top: "Active Stat: Points Per Game"
**And** the current phase is shown: "Phase 1: Card Changes" or "Phase 2: Steal" or "Phase 3: Final Draw"
**And** the current turn player is highlighted with a pulse border and "Now Playing" label
**And** when any player changes their card, I see the new card instantly within 500ms (NFR7)
**And** SpectatorState.cs read-only projection in Features/Spectator/Models/ contains full game state for rendering

### Story 5.3: OBS-Optimized Layout (16:9 Aspect Ratio)

As a content creator,
I want the spectator view optimized for OBS capture,
So that I can overlay the game state on my stream without manual adjustments.

**Acceptance Criteria:**

**Given** I open /spectate/{roomCode} in OBS Browser Source
**When** the page renders
**Then** the layout uses a fixed 16:9 aspect ratio (1920x1080px recommended, scales down proportionally)
**And** SpectatorView.razor.css sets aspect-ratio: 16/9 with container-type: size
**And** the layout is compact and leaves space for content creator webcams (cards in corners/edges)
**And** all text is legible at 1920x1080 resolution (minimum 18px font size for player names, 24px for stats)
**And** the background is semi-transparent or solid color (configurable) for chroma key or direct overlay
**And** no scroll bars appear (all content fits within viewport)
**And** the layout renders correctly in OBS without visual artifacts or layout breaks (NFR42, NFR43)
**And** a "?obs=true" query parameter hides unnecessary UI elements (e.g., navigation, footer)

### Story 5.4: Real-Time Spectator Updates via SignalR Groups

As a spectator,
I want the view to update instantly when players take actions,
So that I never miss a moment and stay synchronized with the game.

**Acceptance Criteria:**

**Given** I am connected to the spectator view
**When** GameHub.JoinRoomAsync(roomCode, "Spectator Name", PlayerRole.Spectator) is called
**Then** I am added to SignalR group "Room_{roomCode}_Spectators"
**And** I am also added to group "Room_{roomCode}_All" to receive all game events
**And** when GameStateService.StateChanged event fires, GameHub broadcasts to Room_{roomCode}_All
**And** spectators receive the full unfiltered GameState (all cards visible)
**And** SpectatorView.razor listens to hubConnection.On<GameState>("ReceiveGameStateUpdate", callback)
**And** when a card changes, the spectator view updates within 1 second (NFR4)
**And** multiple spectators can watch simultaneously without impacting performance (NFR13: unlimited spectators)
**And** spectator disconnections do not trigger game pause or affect players (NFR32)
**And** spectators can join mid-game and see the current state immediately

---

## Epic 6: Steal Phase & Final Draw

Players can force-trade cards with the next player in Phase 2 (with confirmation), and the final player draws an additional card with stats added to their current card in Phase 3.

### Story 6.1: Implement Steal Action with Confirmation Dialog

As a player,
I want to steal the card from the next player in turn order during Phase 2,
So that I can take a card I believe is better than mine based on their behavior.

**Acceptance Criteria:**

**Given** the game is in Phase 2 (Steal) and it is my turn
**When** I click the "Steal Card" button in PlayerView.razor
**Then** a confirmation dialog appears showing "¿Robar carta de [NextPlayerName]?"
**And** the dialog has "Confirm" and "Cancel" buttons
**And** if I click "Cancel", the dialog closes and no action is taken
**And** if I click "Confirm", GameHub.ExecuteActionAsync(roomCode, StealCardAction) is invoked
**And** the server validates: it is my turn, phase is Steal, and I haven't stolen yet this phase
**And** if validation passes, my card and the next player's card are swapped atomically
**And** the target player cannot refuse the steal (FR25)
**And** both players' cards are updated in GameState
**And** GameState is persisted to Azure Tables
**And** "ReceiveGameStateUpdate" is broadcast with visual feedback "Player [MyName] stole [TargetName]'s card!"
**And** the turn advances to the next player
**And** when all players have completed their steal turns, phase transitions to FinalDraw via GameStateMachine

### Story 6.2: Final Draw Action (Last Player Draws Additional Card)

As the last player in turn order,
I want to draw an additional card in Phase 3,
So that I have a chance to improve my position after others have stolen.

**Acceptance Criteria:**

**Given** the game transitions to Phase 3 (FinalDraw) and I am the last player in TurnOrder
**When** the phase begins
**Then** I automatically see a "Draw Final Card" button enabled on my PlayerView.razor
**And** other players see a message "Waiting for [LastPlayerName] to draw final card"
**And** when I click "Draw Final Card", GameHub.ExecuteActionAsync(roomCode, FinalDrawAction) is invoked
**And** the server validates: phase is FinalDraw and I am the last player in TurnOrder
**And** if validation passes, CardDeckService.DrawCard() gives me a new card
**And** my Player.BonusCard property stores this additional card (separate from CurrentCard)
**And** GameState is persisted to Azure Tables
**And** "ReceiveGameStateUpdate" is broadcast to all participants
**And** after the final draw, phase transitions to Completed via GameStateMachine

### Story 6.3: Stat Addition Logic for Final Draw

As the system,
I want to add the final draw card's stat to the last player's current card stat,
So that the final player has a combined total for winner calculation.

**Acceptance Criteria:**

**Given** the last player has drawn their bonus card in Phase 3
**When** the game calculates final scores (transitions to Completed phase)
**Then** for the last player, Player.CombinedStatValue = CurrentCard.[SelectedStat] + BonusCard.[SelectedStat]
**And** for all other players, CombinedStatValue = CurrentCard.[SelectedStat]
**And** the winner is determined by the highest CombinedStatValue across all players
**And** if there is a tie, the player who appears first in the original TurnOrder wins (deterministic tiebreaker)
**And** the eliminated player is the one with the lowest CombinedStatValue
**And** the calculation logic is in GameEngine.cs in Features/Game/
**And** GameEngineTests.cs validates the stat addition and winner determination logic
**And** the calculation is deterministic and correct (NFR35)

---

## Epic 7: Controlled Reveal & Winner Announcement

Content creators can trigger the final reveal with a "Prepare Reveal" button, players see a 3-2-1 countdown, cards are revealed progressively (last place → first place), winner is celebrated with confetti, and results show attribution-balanced feedback (winner=skill, loser=luck).

### Story 7.1: Creator-Controlled "Prepare Reveal" Button

As a content creator,
I want to manually trigger the final reveal with a countdown,
So that I can ensure my cameras are recording before capturing authentic reactions.

**Acceptance Criteria:**

**Given** the game is in Completed phase (all actions finished) and I am the room creator
**When** PlayerView.razor detects phase is Completed
**Then** I see a prominent "Prepare Reveal" button (only visible to room creator)
**And** other players see "Waiting for reveal..." message
**And** when I click "Prepare Reveal", GameHub.TriggerRevealAsync(roomCode) is invoked
**And** the server broadcasts "ReceiveRevealCountdown" to Room_{roomCode}_All
**And** all players and spectators see a 3-2-1 countdown overlay on their screens
**And** the countdown uses large text (72px) with fade-in animation
**And** each number displays for 1 second: "3..." (1s), "2..." (1s), "1..." (1s), "Reveal!" (0.5s)
**And** after the countdown completes, the progressive reveal animation begins automatically
**And** the creator has full control of timing (can wait to prepare cameras before clicking)

### Story 7.2: Progressive Card Reveal Animation (Last to First Place)

As a player,
I want to see cards revealed progressively from last place to first place,
So that the suspense builds and I experience the dramatic climax.

**Acceptance Criteria:**

**Given** the reveal countdown has completed
**When** the reveal animation begins
**Then** players are sorted by CombinedStatValue (lowest to highest)
**And** cards are revealed one by one with 2-second intervals
**And** each reveal shows: player name, their card(s), final stat value, and rank position
**And** the last place player (eliminated) is revealed first with neutral text "4th Place: [PlayerName] - [StatValue]"
**And** 3rd place is revealed next, then 2nd place
**And** the winner is revealed last with celebration
**And** for the final player (last in TurnOrder), both CurrentCard and BonusCard are shown with stat addition: "[Stat1] + [Stat2] = [CombinedStatValue]"
**And** each reveal includes a card flip animation (rotateY transform)
**And** spectators see the same reveal animation simultaneously
**And** a "Skip to Results" button allows users to skip the animation and see final rankings immediately

### Story 7.3: Winner Celebration and Attribution-Balanced Feedback

As a winner or loser,
I want to see feedback that makes winning feel like skill and losing feel like luck,
So that the game remains fun and encourages replay.

**Acceptance Criteria:**

**Given** the final reveal is complete
**When** the winner is displayed
**Then** confetti animation plays for 3 seconds over the winner's card
**And** the winner sees the message "¡Gran decisión! You read your opponents well!"
**And** the winner's name is highlighted with a gold border and crown icon
**And** for 2nd and 3rd place players, the message is neutral: "This round goes to [WinnerName]"
**And** for the eliminated player (last place), the message is "The deck didn't favor you this round" (attribution to luck, not skill)
**And** no player is labeled "LOSER" or given negative/humiliating feedback
**And** the feedback language reinforces: winner = skill, loser = bad luck
**And** all feedback appears simultaneously across all views (players and spectators)
**And** the results screen remains visible for 10 seconds before showing "Play Again" button
**And** confetti uses CSS particles or lightweight library (not heavy animation that impacts NFR5)

---

## Epic 8: Play Again & Room Lifecycle

Players can immediately start a new round with the same participants (<30s setup), maintaining room state; inactive rooms are automatically cleaned up after 1 hour.

### Story 8.1: "Play Again" Button with Quick Setup

As a player,
I want to start a new round immediately after the current game ends,
So that I can maintain momentum and get revenge without recreating the room.

**Acceptance Criteria:**

**Given** the game has completed and results are displayed
**When** the results screen shows for 10 seconds
**Then** a prominent "Play Again" button appears for all players
**And** the room creator sees an additional option: "Change Stat" checkbox (to select a different stat for the next round)
**And** when any player clicks "Play Again", they vote for replay
**And** when the room creator clicks "Play Again", GameHub.StartNewRoundAsync(roomCode, newStat?) is invoked
**And** the server validates: game is in Completed phase and caller is room creator
**And** if validation passes, a new GameState is initialized with the same players
**And** TurnOrder is re-shuffled randomly for fairness
**And** each player's RemainingChanges resets to 3
**And** a new shuffled deck is created
**And** if "Change Stat" was checked, the creator selects a new stat; otherwise, same stat is used
**And** GameState.CurrentPhase is set to CardChanges
**And** all players are redirected to the game view within 30 seconds of clicking "Play Again"
**And** no player has advantages or handicaps from the previous round (clean slate)

### Story 8.2: Room Cleanup Service (IHostedService Background Worker)

As a system administrator,
I want inactive rooms automatically cleaned up after 1 hour,
So that database storage and costs remain within budget (NFR15: <$50/month).

**Acceptance Criteria:**

**Given** the application is running
**When** RoomCleanupService (IHostedService) starts
**Then** the service runs a background task every 30 minutes
**And** the task queries Azure Tables for all rooms where LastActivity < DateTime.UtcNow - 1 hour
**And** for each expired room, the service deletes the RoomEntity and GameStateEntity from Azure Tables
**And** the service logs "Deleted inactive room {RoomCode}, last activity: {LastActivity}" via ILogger
**And** if deletion fails, the error is logged but does not crash the service
**And** the service is registered in Program.cs: builder.Services.AddHostedService<RoomCleanupService>()
**And** LastActivity timestamp is updated on every game state change (UpdateStateAsync)
**And** inactive room data is purged completely (NFR20, NFR25 compliance)
**And** the cleanup service has no impact on active games or performance

---

## Epic 9: Reconnection & Resilience

Disconnected players can reconnect within 30 seconds and resume their position with game state fully restored; spectators can disconnect/reconnect without affecting gameplay.

### Story 9.1: Automatic Reconnection Logic (SignalR Circuit Handler)

As a player,
I want my connection to automatically reconnect if I lose network connectivity,
So that I can resume playing without manual intervention.

**Acceptance Criteria:**

**Given** I am connected to the game via SignalR
**When** my network connection is lost
**Then** SignalR automatically attempts to reconnect within 5 seconds (NFR10)
**And** the reconnection uses exponential backoff: 0s, 2s, 10s, 30s intervals
**And** PlayerView.razor displays a "Reconectando..." status message overlay
**And** ReconnectionStatus.razor component in Shared/Components/ shows connection state: Connecting, Connected, Reconnecting, Disconnected
**And** when reconnection succeeds, the component displays "Reconectado!" for 2 seconds then fades out
**And** the reconnection logic is configured in Program.cs: hubConnection.WithAutomaticReconnect()
**And** during reconnection, user actions are queued locally (optional enhancement) or disabled
**And** if reconnection fails after 30 seconds, the user sees "Connection lost. Please refresh the page."

### Story 9.2: Game Pause on Player Disconnect (30-Second Grace Period)

As a player,
I want the game to pause when a player disconnects,
So that they have time to reconnect without missing their turn.

**Acceptance Criteria:**

**Given** a player disconnects during an active game
**When** GameHub.OnDisconnectedAsync() is triggered
**Then** the server checks if the disconnected user has PlayerRole.Player (not Spectator)
**And** if it's a player, GameState.IsPaused is set to true
**And** GameState.DisconnectedPlayerId stores the player's ID
**And** GameState.PausedAt stores DateTime.UtcNow
**And** "ReceiveGamePaused" is broadcast to Room_{roomCode}_All with message "Game paused: [PlayerName] disconnected"
**And** all remaining players see "Waiting for [PlayerName] to reconnect..." message
**And** a 30-second countdown timer is displayed: "Game will resume or end in: 28s..."
**And** no player can take actions while IsPaused = true
**And** if the player reconnects within 30 seconds, GameState.IsPaused is set to false and game resumes immediately
**And** if 30 seconds elapse without reconnection, the game continues without the disconnected player or ends (based on player count)
**And** spectator disconnections do NOT trigger game pause (NFR32)

### Story 9.3: State Restoration from Azure Tables on Reconnect

As a player,
I want my game state fully restored when I reconnect,
So that I can continue playing exactly where I left off.

**Acceptance Criteria:**

**Given** I successfully reconnect to the SignalR hub after disconnection
**When** PlayerView.razor.cs detects reconnection (OnAfterRenderAsync checks circuit state)
**Then** the component calls GameStateService.GetStateAsync(roomCode)
**And** the service queries Azure Tables for GameStateEntity with PartitionKey = RoomCode
**And** the query completes within 2 seconds (NFR11)
**And** the JSON payload is deserialized to GameState using System.Text.Json
**And** the component rehydrates local state with: my current card, remaining changes, turn order, current phase, whose turn it is
**And** the UI updates immediately with StateHasChanged()
**And** I see all game information exactly as it was before disconnection
**And** if it was my turn before disconnect and I reconnect within 30s, I can resume my turn
**And** the restoration logic is testable via mocked TableStorageClient
**And** if Azure Tables query fails, the component retries up to 3 times before showing error

---

## Epic 10: Responsive Design & Cross-Device UX

All views (player & spectator) work seamlessly on mobile (320px+), tablet, and desktop with touch and mouse interactions; mobile player view is optimized for one-hand use with privacy features.

### Story 10.1: Mobile-First Responsive Layout (320px Minimum Width)

As a mobile user,
I want the player view to work perfectly on my smartphone,
So that I can play comfortably on any device.

**Acceptance Criteria:**

**Given** I access the game on a mobile device (320px-768px width)
**When** PlayerView.razor renders
**Then** the layout uses portrait orientation by default
**And** all interactive elements (buttons, inputs) are at least 44x44px (touch target size)
**And** text is legible without zooming (minimum 16px font size)
**And** the card display is centered and scaled proportionally
**And** the viewport meta tag is configured: `<meta name="viewport" content="width=device-width, initial-scale=1">`
**And** CSS uses mobile-first approach with min-width media queries
**And** Bootstrap 5 grid system is used for responsive layout: col-12 on mobile, col-md-6 on tablet, col-lg-4 on desktop
**And** on tablets (768px-1024px), the layout adapts to landscape orientation
**And** on desktop (>1024px), the layout uses wider columns and more spacing
**And** no horizontal scrolling occurs at any breakpoint (NFR39)

### Story 10.2: Touch Interactions for Mobile (One-Hand Optimization)

As a mobile player,
I want all controls within thumb reach,
So that I can play with one hand while holding my phone.

**Acceptance Criteria:**

**Given** I am playing on a mobile device with touch input
**When** I interact with the game
**Then** the primary action buttons ("Change Card", "Keep This Card", "Steal Card") are positioned in the bottom third of the screen (thumb zone)
**And** buttons are large (minimum 48px height) with spacing between them (minimum 8px gap)
**And** tap-hold to reveal card works with 300ms hold duration and provides haptic feedback (navigator.vibrate(50))
**And** swipe gestures are NOT used (to avoid accidental actions)
**And** double-tap is disabled (to prevent zoom on iOS)
**And** touch interactions have visual feedback (active state with :active pseudo-class)
**And** all touch events use passive event listeners for performance
**And** the layout respects iOS safe areas (notch, home indicator): padding: env(safe-area-inset-top) env(safe-area-inset-right) env(safe-area-inset-bottom) env(safe-area-inset-left)
**And** touch interactions work correctly on both iOS Safari (iOS 14+) and Android Chrome (NFR37, NFR41)

### Story 10.3: Desktop Mouse/Keyboard Interactions

As a desktop user,
I want to use mouse and keyboard for efficient gameplay,
So that I can leverage my preferred input methods.

**Acceptance Criteria:**

**Given** I am playing on a desktop browser with mouse and keyboard
**When** I interact with the game
**Then** click-hold (mousedown + mouseup) reveals card on hover (equivalent to tap-hold on mobile)
**And** buttons have hover states with visual feedback (color change, scale transform)
**And** keyboard navigation works with Tab key to move between interactive elements
**And** Enter key activates focused buttons
**And** Escape key closes modal dialogs (e.g., steal confirmation)
**And** all interactive elements have visible focus indicators (outline or custom style)
**And** cursor changes to pointer on hoverable elements
**And** tooltips appear on hover for action buttons (e.g., "Change your current card for a new one")
**And** right-click context menu is disabled on game elements (prevent accidental actions)
**And** the layout uses wider columns and more spacing than mobile (better use of screen real estate)

### Story 10.4: Cross-Browser Compatibility Testing

As a developer,
I want the game to work on all supported browsers,
So that users have a consistent experience regardless of their browser choice.

**Acceptance Criteria:**

**Given** the game is fully implemented
**When** I test on supported browsers
**Then** full functionality works on Chrome (last 2 versions) on Windows, macOS, and Android (NFR36)
**And** full functionality works on Edge (last 2 versions) on Windows (NFR36)
**And** full functionality works on Opera (last 2 versions, Chromium-based) on Windows and macOS (NFR36)
**And** full functionality works on iOS Safari (iOS 14+) on iPhone and iPad (NFR37)
**And** on unsupported browsers (Internet Explorer, legacy browsers), a graceful degradation message appears: "Testing BMad requires a modern browser. Please use Chrome, Edge, Opera, or Safari." (NFR38)
**And** the browser detection logic is in a BrowserCompatibility.razor component
**And** SignalR WebSocket transport works on all supported browsers
**And** animations maintain 30fps on mobile devices (tested on iPhone 8 or equivalent)
**And** no visual artifacts or layout breaks occur in any supported browser
**And** CSS prefixes are added automatically via PostCSS autoprefixer (or equivalent)
**And** compatibility testing is documented in tests/Compatibility/BrowserTestResults.md

