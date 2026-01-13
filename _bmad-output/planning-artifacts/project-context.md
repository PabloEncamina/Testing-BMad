---
project_name: 'Testing BMad'
user_name: 'Oh Gran Maestro'
date: '2026-01-13'
sections_completed: ['technology_stack', 'language_rules', 'vsa_architecture', 'critical_rules']
status: 'complete'
rule_count: 50
optimized_for_llm: true
source_documents:
  - '_bmad-output/planning-artifacts/architecture.md'
  - '_bmad-output/planning-artifacts/prd.md'
workflow_type: 'generate-project-context'
status: 'in-progress'
---

# Project Context for AI Agents

_This file contains critical rules and patterns that AI agents must follow when implementing code in this project. Focus on unobvious details that agents might otherwise miss._

---

## Technology Stack & Versions

### Core Technologies

- **.NET 8 (LTS) - RECOMMENDED** | **.NET 9 - ALLOWED**
  - **Recommended**: `<TargetFramework>net8.0</TargetFramework>` (LTS until Nov 2026)
  - **Allowed**: `<TargetFramework>net9.0</TargetFramework>` (requires migration to .NET 10 in Nov 2025)
  - **First Principle**: LTS matters at scale; for <10 rooms, migration cost is trivial (~1 day)
  - **Required**: Choose ONE target explicitly (agents must not mix net8.0 and net9.0)
  - C# 12 features: nullable reference types, file-scoped namespaces, primary constructors

- **Blazor Server** - Server-side rendering UI framework
  - SignalR nativo integrado (NO Azure SignalR Service)
  - Circuit scoped services for state management
  - Hot reload: `dotnet watch run`
  - Render mode: `@rendermode InteractiveServer` only

### Azure Services

- **Azure Data Tables SDK**
  - Version: `12.*` (major version 12, minor updates allowed)
  - **First Principle**: Simple CRUD operations rarely affected by minor version changes
  - **Update strategy**: Verify release notes before major version bump (13.x)
  - PartitionKey/RowKey schema (see Architecture)
  - Connection: User Secrets (dev), App Settings (prod)

- **Azure App Service** - Hosting (Basic B1 tier)
- **Application Insights** - Observability

### State Management

- **Custom FSM - RECOMMENDED** for this project
  - **First Principle**: 3 linear states (CardChanges→Steal→FinalDraw) = pattern matching sufficient
  - Use `switch` expression: `GamePhase NextPhase(GamePhase current) => current switch { ... }`
  - Benefits: Zero dependencies, 30 lines code, full control, easier testing
  
- **Stateless Library - OPTIONAL**
  - Use only if FSM grows complex (branches, nested states, guards)
  - Current scope doesn't justify 200KB dependency

### Real-time Communication

- **SignalR** - Native in Blazor Server
  - WebSocket transport with automatic reconnection
  - Groups: `Room_{code}_Players`, `Room_{code}_Spectators`

### Serialization

- **System.Text.Json** - Native .NET 8
  - ⚠️ **CRITICAL**: NO Newtonsoft.Json (architectural decision)
  - **Source Generators - OPTIONAL**
    - **First Principle**: Optimization valuable only when gain > complexity cost
    - For <10 rooms, 2ms/broadcast savings is imperceptible
    - **Use source generators IF**:
      - Hot path (>100 serializations/sec measured)
      - Large objects (>10KB)
    - **Default**: Reflection-based (simpler, sufficient for project scale)
  - Naming: camelCase (`JsonNamingPolicy.CamelCase`)

### Testing Stack

- **bUnit** - Blazor component testing
  - Version: `1.*` (minor updates allowed, accept test rewrites as cost of staying current)
  - **First Principle**: Prefer bug fixes > version stability for non-production code
  
- **xUnit** - Test runner
  - Version: `2.*` (compatible with bUnit 1.x)
  
- **Moq** - Service mocking
  - Version: `4.*` (minor updates allowed)

### Development Tools

- **Azurite** - Local Azure Tables
  - `docker run -p 10002:10002 mcr.microsoft.com/azure-storage/azurite`
  - Connection: `UseDevelopmentStorage=true`

### Version Philosophy

**From First Principles:**

1. **LTS vs Latest**: LTS critical at scale (>100 servers); for small projects, accept migration costs
2. **Version Locking**: Only lock when breaking changes > security/bugfix value
3. **Optimization**: Only optimize (source generators) when measurement proves need
4. **Dependencies**: Prefer simple code > libraries for simple problems (FSM example)

**Practical Strategy:**
- Major versions: Validate release notes, update if no breaking changes in used APIs
- Minor versions: Auto-update (CI catches breaks)
- Patch versions: Always auto-update (security fixes)

---

## Critical Implementation Rules

### C# Language Rules

**Nullable Reference Types (NRT) - ENABLED**
- All projects must have `<Nullable>enable</Nullable>` in .csproj
- ⚠️ **DO NOT use `!` null-forgiving operator** except for framework limitations
- **Preferred**: Use null checks (`if (value is null)`) or null-coalescing (`value ?? default`)
- **WHY**: `!` suppresses warnings, hides potential bugs

**File-Scoped Namespaces - REQUIRED**
```csharp
// ✅ CORRECT
namespace NbaCardGame.Features.Rooms;

public class RoomService { }

// ❌ WRONG - Traditional block namespace
namespace NbaCardGame.Features.Rooms
{
    public class RoomService { }
}
```

**Primary Constructors - ALLOWED**
```csharp
// ✅ CORRECT - Primary constructor for DI
public class GameStateService(
    ILogger<GameStateService> logger,
    IGameStateRepository repository) : IGameStateService
{
    // Fields automatically created
}

// ⚠️ CAUTION: Primary constructor parameters are NOT fields
// Access via parameter name, not `this.logger`
```

**Pattern Matching - PREFERRED**
```csharp
// ✅ PREFERRED - Switch expression
public GamePhase NextPhase(GamePhase current) => current switch
{
    GamePhase.CardChanges => GamePhase.Steal,
    GamePhase.Steal => GamePhase.FinalDraw,
    GamePhase.FinalDraw => throw new InvalidOperationException("Game complete"),
    _ => throw new ArgumentException($"Unknown phase: {current}")
};

// ❌ AVOID - Traditional switch statement (more verbose)
```

**Async/Await - ALWAYS for I/O**
- **CRITICAL**: All SignalR Hub methods must be `async Task`
- **CRITICAL**: All Azure Tables operations must be `await`ed
- ⚠️ **DO NOT use `.Result` or `.Wait()`** - causes deadlocks in Blazor Server
```csharp
// ✅ CORRECT
public async Task<GameState> GetGameStateAsync(string roomCode)
{
    var entity = await _repository.GetAsync(roomCode);
    return Map(entity);
}

// ❌ WRONG - Blocking call causes circuit deadlock
public GameState GetGameState(string roomCode)
{
    var entity = _repository.GetAsync(roomCode).Result; // DEADLOCK!
    return Map(entity);
}
```

**LINQ - Use Query Syntax Sparingly**
- **Preferred**: Method syntax for simple queries
- **Allowed**: Query syntax for complex joins
```csharp
// ✅ PREFERRED - Method syntax
var activePlayers = players.Where(p => p.IsActive).ToList();

// ⚠️ ALLOWED but verbose - Query syntax
var activePlayers = (from p in players
                     where p.IsActive
                     select p).ToList();
```

---

### Blazor-Specific Rules

**Component Lifecycle - Critical Order**
```csharp
// ✅ CORRECT lifecycle order
protected override void OnInitialized() { }        // 1st - Sync init
protected override async Task OnInitializedAsync() { } // 2nd - Async init
protected override void OnParametersSet() { }      // 3rd - After @Parameters set
protected override async Task OnParametersSetAsync() { } // 4th
protected override void OnAfterRender(bool firstRender) { } // 5th - After DOM render

// ⚠️ AVOID StateHasChanged() in OnInitialized - not yet rendered
// ✅ USE StateHasChanged() in event handlers, after async operations
```

**@inject vs Constructor Injection**
```csharp
// ✅ CORRECT for components - @inject
@inject IGameStateService GameStateService
@inject NavigationManager Navigation

// ❌ WRONG for components - Constructor injection not supported
public GameBoard(IGameStateService service) { } // Blazor doesn't support this

// ✅ CORRECT for services - Constructor injection
public class GameStateService(IGameStateRepository repository) { }
```

**RenderFragment vs ChildContent**
```csharp
// ✅ CORRECT - ChildContent for default slot
[Parameter] public RenderFragment? ChildContent { get; set; }

// ✅ CORRECT - Named RenderFragment for multiple slots
[Parameter] public RenderFragment? Header { get; set; }
[Parameter] public RenderFragment? Footer { get; set; }

// Usage in parent:
<CardDisplay>
    <Header><h3>Card Title</h3></Header>
    <ChildContent><p>Card content</p></ChildContent>
</CardDisplay>
```

**EventCallback - ALWAYS for parent-child communication**
```csharp
// ✅ CORRECT - EventCallback<T> for type safety
[Parameter] public EventCallback<string> OnRoomJoined { get; set; }

// Invoke:
await OnRoomJoined.InvokeAsync(roomCode);

// ❌ WRONG - Action<T> doesn't work with async rendering
[Parameter] public Action<string> OnRoomJoined { get; set; }
```

**@rendermode - EXPLICIT Required**
```razor
@* ✅ CORRECT - Explicit render mode *@
@page "/game/{RoomCode}"
@rendermode InteractiveServer

@* ❌ WRONG - Missing render mode = Static SSR (no interactivity) *@
@page "/game/{RoomCode}"
```

**CSS Isolation - SCOPED Preferred**
```
// File structure:
GameBoard.razor
GameBoard.razor.css  ← Scoped styles (preferred)

// ✅ Scoped CSS applies only to GameBoard component
// Generated class: .card[b-xyz123] { }

// ⚠️ Global CSS (wwwroot/css/app.css) only for:
// - Layout styles
// - CSS variables
// - Utility classes
```

**JavaScript Interop - IJSRuntime**
```csharp
// ✅ CORRECT - Async JSInterop
@inject IJSRuntime JS

await JS.InvokeVoidAsync("console.log", "Message");
var result = await JS.InvokeAsync<string>("myFunction", arg1, arg2);

// ⚠️ CRITICAL: JSInterop NOT available in OnInitialized
// ✅ USE: OnAfterRender(firstRender: true) for JS interop
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        await JS.InvokeVoidAsync("initializeComponent");
    }
}
```

---

### Anti-Patterns to AVOID

**❌ NEVER: Dispose Scoped Services**
```csharp
// ❌ WRONG - Blazor manages scoped service lifetime
public class GameBoard : IDisposable
{
    [Inject] IGameStateService Service { get; set; }
    
    public void Dispose() => Service.Dispose(); // DON'T DO THIS
}

// ✅ CORRECT - Only dispose resources YOU created
public class GameBoard : IDisposable
{
    private readonly CancellationTokenSource _cts = new();
    
    public void Dispose() => _cts.Dispose(); // Dispose YOUR resources only
}
```

**❌ NEVER: Use Task.Run in Blazor Components**
```csharp
// ❌ WRONG - Task.Run escapes circuit context
await Task.Run(async () => await LoadDataAsync());

// ✅ CORRECT - Direct async/await stays in circuit
await LoadDataAsync();
```

**❌ NEVER: Mutate @Parameters Inside Component**
```csharp
[Parameter] public GameState CurrentState { get; set; } = null!;

// ❌ WRONG - Mutating parameter
CurrentState.Phase = GamePhase.Steal;

// ✅ CORRECT - Raise event to parent, let parent mutate
await OnPhaseChanged.InvokeAsync(GamePhase.Steal);
```

**❌ AVOID: Synchronous I/O in Blazor**
```csharp
// ❌ WRONG - File.ReadAllText is synchronous
var json = File.ReadAllText("data.json");

// ✅ CORRECT - Async I/O
var json = await File.ReadAllTextAsync("data.json");
```

---

### Vertical Slice Architecture (VSA) Rules

**Feature Folder Structure - STRICT**
```
Features/
  ├── Rooms/               ← Slice 1
  │   ├── CreateRoom.razor
  │   ├── JoinRoom.razor
  │   ├── RoomService.cs
  │   └── Models/
  │       └── RoomDto.cs
  ├── Game/                ← Slice 2
  │   ├── GameBoard.razor
  │   ├── GameStateService.cs
  │   └── Models/
  └── Spectator/           ← Slice 3
      ├── SpectatorView.razor
      └── SpectatorService.cs
```

**Cross-Slice Dependencies - FORBIDDEN**
```csharp
// ❌ WRONG - Game slice references Rooms slice
namespace NbaCardGame.Features.Game;

using NbaCardGame.Features.Rooms; // FORBIDDEN!

public class GameStateService(RoomService roomService) { }

// ✅ CORRECT - Both slices use shared abstraction
namespace NbaCardGame.Shared.Interfaces;
public interface IRoomProvider { }

// Features/Rooms/RoomService.cs implements IRoomProvider
// Features/Game/GameStateService.cs depends on IRoomProvider
```

**Shared Components - DUMB ONLY**
```
Shared/
  ├── Components/          ← Dumb components (no logic, no DI)
  │   ├── CardDisplay.razor
  │   ├── PlayerStatus.razor
  │   └── GameBoard.razor  ❌ WRONG - Has business logic
  ├── Models/              ← DTOs, enums, constants
  │   ├── NbaCard.cs
  │   └── GamePhase.cs
  └── Interfaces/          ← Shared abstractions
      └── IGameStateService.cs
```

**Smart vs Dumb Component Pattern**
```razor
@* ✅ SMART Component (Feature page) *@
@page "/game/{RoomCode}"
@inject IGameStateService GameStateService
@inject IHubContext<GameHub> HubContext

<GameBoardComponent CurrentState="@_gameState" OnActionExecuted="HandleAction" />

@code {
    private GameState _gameState = new();
    
    private async Task HandleAction(PlayerAction action)
    {
        _gameState = await GameStateService.ExecuteActionAsync(action);
        await HubContext.Clients.Group($"Room_{RoomCode}_Players").SendAsync("GameStateChanged", _gameState);
    }
}

@* ✅ DUMB Component (Shared/) *@
@* NO @inject, NO async logic, ONLY @Parameters *@
<div class="game-board">
    <PlayerStatusComponent Player="@CurrentState.CurrentPlayer" />
    <CardDisplayComponent Cards="@CurrentState.AvailableCards" />
</div>

@code {
    [Parameter] public GameState CurrentState { get; set; } = null!;
    [Parameter] public EventCallback<PlayerAction> OnActionExecuted { get; set; }
}
```

**File Naming - CONSISTENT**
```
✅ CORRECT naming:
Features/Rooms/CreateRoom.razor         (page component)
Features/Rooms/CreateRoom.razor.cs      (code-behind if needed)
Features/Rooms/CreateRoom.razor.css     (scoped styles)
Features/Rooms/RoomService.cs           (service)
Features/Rooms/Models/RoomDto.cs        (DTO)

❌ WRONG naming:
Features/Rooms/create-room.razor        (kebab-case)
Features/Rooms/createRoom.razor         (camelCase)
Features/Rooms/room_service.cs          (snake_case)
```

**Service Registration - BY SLICE**
```csharp
// ✅ CORRECT - Extension method per slice
public static class RoomsServiceExtensions
{
    public static IServiceCollection AddRoomsFeature(this IServiceCollection services)
    {
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        return services;
    }
}

// Program.cs
builder.Services.AddRoomsFeature();
builder.Services.AddGameFeature();
builder.Services.AddSpectatorFeature();

// ❌ WRONG - All services in Program.cs (tight coupling)
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<GameStateService>();
// ... 50 more registrations
```

---

### SignalR Architecture Rules

**Hub Design - SINGLE Hub**
```csharp
// ✅ CORRECT - Single GameHub for all game operations
public class GameHub : Hub
{
    // Room operations
    public async Task JoinRoomAsync(string roomCode, string playerName) { }
    
    // Game operations
    public async Task ExecuteActionAsync(PlayerAction action) { }
    
    // Spectator operations
    public async Task JoinAsSpectatorAsync(string roomCode) { }
}

// ❌ WRONG - Multiple hubs (RoomHub, GameHub, SpectatorHub)
// Causes connection management complexity
```

**SignalR Groups - NAMING CONVENTION**
```csharp
// ✅ CORRECT - Consistent group naming
await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Players");
await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Spectators");

// Pattern: Room_{code}_{role}
// {code}: 6-char room code (e.g., ABC123)
// {role}: Players | Spectators

// ❌ WRONG - Inconsistent naming
await Groups.AddToGroupAsync(Context.ConnectionId, $"room-{roomCode}");
await Groups.AddToGroupAsync(Context.ConnectionId, $"{roomCode}_spectators");
```

**Client Method Naming - CONSISTENT**
```csharp
// ✅ CORRECT - PascalCase client methods (matches C# convention)
await Clients.Group($"Room_{roomCode}_Players").SendAsync("GameStateChanged", gameState);
await Clients.Caller.SendAsync("RoomJoined", roomCode);
await Clients.Others.SendAsync("PlayerConnected", playerName);

// JavaScript/TypeScript client:
hubConnection.on("GameStateChanged", (gameState) => { });

// ❌ WRONG - Inconsistent naming
await Clients.Group(groupName).SendAsync("game-state-changed", gameState); // kebab
await Clients.Caller.SendAsync("roomJoined", roomCode); // camel
```

**Error Handling - ALWAYS in Hub Methods**
```csharp
// ✅ CORRECT - Try-catch with logging
public async Task ExecuteActionAsync(PlayerAction action)
{
    try
    {
        var gameState = await _gameStateService.ExecuteAsync(action);
        await Clients.Group($"Room_{action.RoomCode}_Players")
            .SendAsync("GameStateChanged", gameState);
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogWarning(ex, "Invalid action: {Action}", action);
        await Clients.Caller.SendAsync("ActionFailed", ex.Message);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error executing action: {Action}", action);
        await Clients.Caller.SendAsync("Error", "An error occurred");
    }
}

// ❌ WRONG - No error handling (client gets no feedback)
public async Task ExecuteActionAsync(PlayerAction action)
{
    var gameState = await _gameStateService.ExecuteAsync(action); // Throws!
    await Clients.Group($"Room_{action.RoomCode}_Players")
        .SendAsync("GameStateChanged", gameState);
}
```

---

### Azure Tables Patterns

**Entity Naming - STRICT SCHEMA**
```csharp
// ✅ CORRECT - Consistent PartitionKey/RowKey schema
public class GameStateEntity : ITableEntity
{
    public string PartitionKey { get; set; } = null!; // Always "RoomCode"
    public string RowKey { get; set; } = "GameState"; // Always literal "GameState"
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    // Game data
    public string GameStateJson { get; set; } = null!;
}

// Storage pattern:
// PartitionKey: "ABC123" (room code)
// RowKey: "GameState" (entity type)

// ❌ WRONG - Inconsistent schema
public class GameStateEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "games"; // WRONG - Same partition for all
    public string RowKey { get; set; } = Guid.NewGuid().ToString(); // WRONG - Random key
}
```

**Query Pattern - PARTITION KEY FIRST**
```csharp
// ✅ CORRECT - Query by PartitionKey (fast)
public async Task<GameState?> GetGameStateAsync(string roomCode)
{
    var entity = await _tableClient.GetEntityAsync<GameStateEntity>(
        partitionKey: roomCode,
        rowKey: "GameState");
    return entity.HasValue ? Deserialize(entity.Value) : null;
}

// ❌ WRONG - Query without PartitionKey (slow table scan)
public async Task<List<GameState>> GetAllGamesAsync()
{
    var query = _tableClient.QueryAsync<GameStateEntity>(
        filter: e => e.RowKey == "GameState"); // NO PARTITION KEY = SLOW!
    // ...
}

// ✅ IF NEEDED: Add secondary index table for queries
// GamesIndexEntity: PartitionKey="all-games", RowKey=RoomCode
```

**TTL Cleanup Pattern**
```csharp
// ✅ CORRECT - Use custom property for TTL tracking
public class GameStateEntity : ITableEntity
{
    public DateTime LastActivityUtc { get; set; }
    public bool IsExpired => DateTime.UtcNow - LastActivityUtc > TimeSpan.FromHours(24);
}

// Background service cleans up expired entities:
var expiredGames = _tableClient.QueryAsync<GameStateEntity>(
    filter: e => e.LastActivityUtc < DateTime.UtcNow.AddHours(-24));

// ❌ Azure Tables doesn't have native TTL (unlike Cosmos DB)
// Must implement custom cleanup logic
```

---

### Testing Structure Rules

**Test File Naming - MIRROR SOURCE**
```
src/NbaCardGame/
  Features/
    Rooms/
      CreateRoom.razor
      RoomService.cs

tests/NbaCardGame.Tests/
  Features/
    Rooms/
      CreateRoomTests.cs      ← Matches CreateRoom.razor
      RoomServiceTests.cs     ← Matches RoomService.cs
```

**bUnit Test Pattern - ARRANGE-ACT-ASSERT**
```csharp
// ✅ CORRECT - Clear AAA structure
[Fact]
public void CreateRoom_RendersCorrectly()
{
    // Arrange
    using var ctx = new TestContext();
    var mockService = new Mock<IRoomService>();
    ctx.Services.AddSingleton(mockService.Object);
    
    // Act
    var cut = ctx.RenderComponent<CreateRoom>();
    
    // Assert
    cut.Find("button").TextContent.Should().Be("Create Room");
}

// ❌ AVOID - No clear structure
[Fact]
public void Test1()
{
    var ctx = new TestContext();
    var cut = ctx.RenderComponent<CreateRoom>();
    cut.Find("button").TextContent.Should().Be("Create Room");
    ctx.Dispose();
}
```

**Mock SignalR in Tests**
```csharp
// ✅ CORRECT - Mock IJSRuntime for SignalR
using var ctx = new TestContext();
ctx.JSInterop.Mode = JSRuntimeMode.Loose; // Allow unmocked JS calls

// Mock Hub connection
var mockHubConnection = new Mock<HubConnection>();
ctx.Services.AddSingleton(mockHubConnection.Object);

var cut = ctx.RenderComponent<GameBoard>();

// ❌ bUnit doesn't support real SignalR connections
// Always mock HubConnection and IJSRuntime
```

---

### Critical Don't-Miss Rules

**🔴 SECURITY: Room Codes - Never Trust Client Input**
```csharp
// ❌ CRITICAL BUG - SQL Injection equivalent for Azure Tables
public async Task<GameState> GetGameAsync(string roomCode)
{
    // Client sends: "ABC123' OR '1'='1"
    var entity = await _tableClient.GetEntityAsync<GameStateEntity>(roomCode, "GameState");
    return Map(entity);
}

// ✅ CORRECT - Validate room code format
public async Task<GameState> GetGameAsync(string roomCode)
{
    if (!Regex.IsMatch(roomCode, @"^[A-Z0-9]{6}$"))
        throw new ArgumentException("Invalid room code format");
    
    var entity = await _tableClient.GetEntityAsync<GameStateEntity>(roomCode, "GameState");
    return Map(entity);
}
```

**🔴 BLAZOR CIRCUIT: Never Block the UI Thread**
```csharp
// ❌ CRITICAL - Causes entire circuit to hang
protected override void OnInitialized()
{
    Task.Delay(5000).Wait(); // DEADLOCK!
    LoadData().Result;       // DEADLOCK!
}

// ✅ CORRECT - Always async
protected override async Task OnInitializedAsync()
{
    await Task.Delay(5000);
    await LoadData();
}
```

**🔴 SIGNALR: Reconnection Handling - REQUIRED**
```csharp
// ❌ WRONG - No reconnection logic
var hubConnection = new HubConnectionBuilder()
    .WithUrl("/_blazor")
    .Build();

await hubConnection.StartAsync();

// ✅ CORRECT - Automatic reconnection with backoff
var hubConnection = new HubConnectionBuilder()
    .WithUrl("/_blazor")
    .WithAutomaticReconnect(new[] {
        TimeSpan.Zero,        // First retry immediate
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(30)
    })
    .Build();

hubConnection.Reconnecting += error =>
{
    _logger.LogWarning("Connection lost, reconnecting...");
    return Task.CompletedTask;
};

hubConnection.Reconnected += connectionId =>
{
    _logger.LogInformation("Reconnected with ID: {ConnectionId}", connectionId);
    // RE-JOIN GROUPS! Circuit state persists but SignalR groups don't
    return RejoinGroupsAsync();
};

await hubConnection.StartAsync();
```

**🔴 STATE MUTATION: Race Conditions in Concurrent Updates**
```csharp
// ❌ CRITICAL BUG - Race condition
private GameState _gameState = new();

public async Task ExecuteAction1Async()
{
    var currentState = _gameState; // Read
    await Task.Delay(100);         // Simulate async work
    _gameState = ModifyState(currentState); // Write - RACE!
}

public async Task ExecuteAction2Async()
{
    var currentState = _gameState; // Read - might read stale state
    await Task.Delay(50);
    _gameState = ModifyState(currentState); // Write - OVERWRITES Action1!
}

// ✅ CORRECT - Pessimistic locking
private readonly SemaphoreSlim _lock = new(1, 1);
private GameState _gameState = new();

public async Task ExecuteActionAsync(PlayerAction action)
{
    await _lock.WaitAsync();
    try
    {
        var currentState = _gameState;
        var newState = await ModifyStateAsync(currentState, action);
        _gameState = newState;
        await BroadcastStateAsync(newState);
    }
    finally
    {
        _lock.Release();
    }
}
```

**🔴 AZURE TABLES: ETag Concurrency - HANDLE CONFLICTS**
```csharp
// ❌ WRONG - Overwrites concurrent updates
public async Task UpdateGameStateAsync(GameState state)
{
    var entity = Map(state);
    await _tableClient.UpdateEntityAsync(entity, ETag.All); // Ignores concurrency!
}

// ✅ CORRECT - Optimistic concurrency with retry
public async Task UpdateGameStateAsync(GameState state)
{
    const int maxRetries = 3;
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            var existing = await _tableClient.GetEntityAsync<GameStateEntity>(
                state.RoomCode, "GameState");
            
            var entity = Map(state);
            entity.ETag = existing.Value.ETag; // Use current ETag
            
            await _tableClient.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Replace);
            return; // Success
        }
        catch (RequestFailedException ex) when (ex.Status == 412) // Precondition Failed
        {
            if (i == maxRetries - 1) throw;
            await Task.Delay(100 * (i + 1)); // Exponential backoff
            // Retry with fresh ETag
        }
    }
}
```

**🔴 MEMORY LEAKS: Dispose IDisposable Resources**
```csharp
// ❌ CRITICAL - Memory leak
public class GameBoard : ComponentBase
{
    private CancellationTokenSource _cts = new();
    private Timer _timer = new Timer(_ => UpdateAsync(), null, 0, 1000);
    
    // Missing IDisposable implementation - LEAK!
}

// ✅ CORRECT - Implement IDisposable
public class GameBoard : ComponentBase, IDisposable
{
    private CancellationTokenSource _cts = new();
    private Timer? _timer;
    
    protected override void OnInitialized()
    {
        _timer = new Timer(_ => UpdateAsync(), null, 0, 1000);
    }
    
    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _timer?.Dispose();
    }
}
```

---

### Edge Cases & Gotchas

**EDGE CASE: Player Disconnects Mid-Action**
```csharp
// ❌ WRONG - Ignores disconnect
public async Task ExecuteActionAsync(PlayerAction action)
{
    var state = await _gameStateService.ExecuteAsync(action);
    await Clients.Group($"Room_{action.RoomCode}_Players")
        .SendAsync("GameStateChanged", state);
    // What if player disconnected between Execute and SendAsync?
}

// ✅ CORRECT - Check connection before state mutation
public async Task ExecuteActionAsync(PlayerAction action)
{
    // Validate player is still connected
    var connectionId = Context.ConnectionId;
    if (!_connectionManager.IsConnected(connectionId))
    {
        _logger.LogWarning("Action from disconnected player ignored");
        return;
    }
    
    var state = await _gameStateService.ExecuteAsync(action);
    
    // Broadcast to all (disconnected player won't receive)
    await Clients.Group($"Room_{action.RoomCode}_Players")
        .SendAsync("GameStateChanged", state);
}
```

**EDGE CASE: Spectator Joins During Active Game**
```csharp
// ❌ WRONG - Spectator sees empty board
public async Task JoinAsSpectatorAsync(string roomCode)
{
    await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Spectators");
    // Spectator added but doesn't get current game state!
}

// ✅ CORRECT - Send current state immediately
public async Task JoinAsSpectatorAsync(string roomCode)
{
    await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomCode}_Spectators");
    
    // CRITICAL: Send current game state to new spectator
    var currentState = await _gameStateService.GetCurrentStateAsync(roomCode);
    if (currentState != null)
    {
        await Clients.Caller.SendAsync("GameStateChanged", currentState);
    }
}
```

**EDGE CASE: Room Code Collision (Birthday Paradox)**
```csharp
// ❌ WRONG - No collision handling
public string GenerateRoomCode()
{
    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    return new string(Enumerable.Range(0, 6)
        .Select(_ => chars[Random.Shared.Next(chars.Length)])
        .ToArray());
}

// ✅ CORRECT - Retry on collision
public async Task<string> GenerateUniqueRoomCodeAsync()
{
    const int maxAttempts = 10;
    for (int i = 0; i < maxAttempts; i++)
    {
        var code = GenerateRoomCode();
        
        var exists = await _tableClient.GetEntityIfExistsAsync<RoomEntity>(code, "Room");
        if (!exists.HasValue)
            return code;
    }
    
    throw new InvalidOperationException("Failed to generate unique room code");
}
```

**EDGE CASE: Multiple Tabs Same User**
```csharp
// ❌ WRONG - Each tab gets separate connection
// User opens 2 tabs → 2 connections → counts as 2 players!

// ✅ CORRECT - Track by nickname, not ConnectionId
public class ConnectionManager
{
    private readonly Dictionary<string, HashSet<string>> _roomConnections = new();
    // Key: RoomCode, Value: Set of ConnectionIds
    
    private readonly Dictionary<string, string> _connectionToNickname = new();
    // Key: ConnectionId, Value: Nickname
    
    public async Task<bool> IsNicknameTakenAsync(string roomCode, string nickname)
    {
        if (!_roomConnections.TryGetValue(roomCode, out var connections))
            return false;
        
        // Check if ANY connection in room has this nickname
        return connections.Any(connId =>
            _connectionToNickname.TryGetValue(connId, out var nick) &&
            nick.Equals(nickname, StringComparison.OrdinalIgnoreCase));
    }
}
```

**EDGE CASE: SignalR Message Size Limit**
```csharp
// ❌ WRONG - Sending 100KB game state
public async Task BroadcastGameStateAsync(GameState state)
{
    await Clients.Group(groupName).SendAsync("GameStateChanged", state);
    // SignalR default max message size: 32KB
    // Large game state with 120 cards × 1KB each = 120KB → FAILS!
}

// ✅ CORRECT - Paginate large payloads OR compress
public async Task BroadcastGameStateAsync(GameState state)
{
    // Option 1: Send only changed data (delta)
    var delta = CalculateDelta(_previousState, state);
    await Clients.Group(groupName).SendAsync("GameStateChanged", delta);
    
    // Option 2: Compress if needed
    if (EstimateSize(state) > 25_000) // 25KB threshold
    {
        var compressed = await CompressAsync(state);
        await Clients.Group(groupName).SendAsync("CompressedGameState", compressed);
    }
    else
    {
        await Clients.Group(groupName).SendAsync("GameStateChanged", state);
    }
}
```

---

### Performance Gotchas

**GOTCHA: N+1 Query Problem**
```csharp
// ❌ WRONG - N+1 queries
public async Task<List<RoomDto>> GetAllRoomsAsync()
{
    var rooms = await _tableClient.QueryAsync<RoomEntity>().ToListAsync();
    
    var result = new List<RoomDto>();
    foreach (var room in rooms) // N iterations
    {
        var players = await GetPlayersAsync(room.Code); // 1 query each = N queries
        result.Add(new RoomDto(room, players));
    }
    return result; // Total: 1 + N queries
}

// ✅ CORRECT - Batch query
public async Task<List<RoomDto>> GetAllRoomsAsync()
{
    var rooms = await _tableClient.QueryAsync<RoomEntity>().ToListAsync();
    
    // Single query for all players
    var allPlayers = await _tableClient
        .QueryAsync<PlayerEntity>(p => rooms.Select(r => r.Code).Contains(p.RoomCode))
        .ToListAsync();
    
    // Group in memory
    var playersByRoom = allPlayers.GroupBy(p => p.RoomCode).ToDictionary(g => g.Key, g => g.ToList());
    
    return rooms.Select(r => new RoomDto(r, playersByRoom.GetValueOrDefault(r.Code, [])))
        .ToList();
}
```

**GOTCHA: Blazor Re-renders on Every StateHasChanged**
```csharp
// ❌ WRONG - Excessive re-renders
public class GameBoard : ComponentBase
{
    private Timer? _timer;
    
    protected override void OnInitialized()
    {
        _timer = new Timer(_ => {
            StateHasChanged(); // Triggers every second even if nothing changed!
        }, null, 0, 1000);
    }
}

// ✅ CORRECT - Re-render only when state actually changes
public class GameBoard : ComponentBase
{
    private GameState _currentState = new();
    
    private async Task OnGameStateChangedAsync(GameState newState)
    {
        if (_currentState.Equals(newState))
            return; // No change, skip re-render
        
        _currentState = newState;
        await InvokeAsync(StateHasChanged); // Re-render only when changed
    }
}
```

---

## Usage Guidelines

**For AI Agents:**
- **CRITICAL**: Read this file BEFORE implementing any code
- Follow ALL rules exactly as documented
- When in doubt, prefer the more restrictive option
- Validate against architecture.md for consistency
- Update this file if new patterns emerge during implementation

**For Humans:**
- Keep this file lean and focused on agent needs
- Update when technology stack changes (version bumps, new dependencies)
- Review quarterly for outdated rules (remove obvious patterns agents already know)
- Add new rules when repeated mistakes are detected
- Remove rules that become enforced by linters/analyzers

**Reference Hierarchy:**
1. **project-context.md** (this file) - Critical implementation rules AI agents must follow
2. **architecture.md** - High-level decisions, trade-offs, project structure
3. **prd.md** - Functional requirements, user stories, acceptance criteria

---

**Last Updated**: 2026-01-13  
**Optimized for**: AI Agent consumption (LLM context efficient)
