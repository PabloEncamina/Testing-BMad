# Story 11.5: Remove Blazor Placeholder Components

Status: done

## Story

As a developer,
I want to remove the default Blazor template components (Counter, Weather),
so that the app only contains relevant NBA card game functionality and has a cleaner navigation.

## Acceptance Criteria

1. **Given** I navigate to the app
   **When** I look at the navigation menu
   **Then** I do NOT see "Counter" or "Weather" links

2. **Given** I try to navigate to /counter or /weather
   **When** the page loads
   **Then** I see a 404 not found page

3. **Given** the placeholder components are removed
   **When** I build the project
   **Then** there are no compilation errors

4. **Given** all placeholder files are deleted
   **When** I run the test suite
   **Then** all tests pass without failures

## Tasks / Subtasks

- [x] Task 1: Remove Counter component
  - [x] Delete Components/Pages/Counter.razor
  - [x] Remove Counter link from NavMenu.razor

- [x] Task 2: Remove Weather component
  - [x] Delete Components/Pages/Weather.razor
  - [x] Remove Weather link from NavMenu.razor

- [x] Task 3: Verify clean build
  - [x] Run dotnet build
  - [x] Ensure no references remain
  - [x] Check for broken links

- [x] Task 4: Update navigation menu
  - [x] Clean up NavMenu.razor spacing
  - [x] Add Create Room and Join Room links
  - [x] Verify navigation works correctly

## Dev Notes

### Files to Delete

1. **Components/Pages/Counter.razor**
   - Default Blazor counter demo component
   - Routes: /counter
   - No dependencies in our codebase

2. **Components/Pages/Weather.razor**
   - Default Blazor weather forecast demo
   - Routes: /weather
   - No dependencies in our codebase

### Files to Modify

1. **Components/Layout/NavMenu.razor** (lines 18-27)
   - Remove Counter NavLink
   - Remove Weather NavLink
   - Keep Home, Create Room, Join Room links

### Current NavMenu Structure

```razor
<NavLink class="nav-link" href="">
    Home
</NavLink>

<NavLink class="nav-link" href="counter">  <!-- REMOVE -->
    Counter
</NavLink>

<NavLink class="nav-link" href="weather">  <!-- REMOVE -->
    Weather
</NavLink>
```

### Expected NavMenu After Cleanup

Should only contain game-relevant navigation:
- Home (/)
- Create Room (/create-room)
- Join Room (/join-room)
- Possibly: Rules/How to Play (future)

### Testing Checklist

1. **Build Verification:**
   - [ ] `dotnet build` succeeds
   - [ ] No missing component references

2. **Navigation Testing:**
   - [ ] NavMenu doesn't show Counter/Weather
   - [ ] /counter returns 404
   - [ ] /weather returns 404

3. **Regression Testing:**
   - [ ] All 103 tests pass
   - [ ] No broken dependencies

### Architecture Considerations

- **Route Cleanup:** Removes unused routes from routing table
- **Code Clarity:** Cleaner project structure without template boilerplate
- **Maintainability:** Easier for new developers to understand project scope
- **Bundle Size:** Minor reduction in final bundle size

### References

- Default Blazor template structure
- ASP.NET Core routing

## Definition of Done

- [ ] Counter.razor deleted
- [ ] Weather.razor deleted
- [ ] NavMenu.razor updated (links removed)
- [ ] Build succeeds without errors
- [ ] All existing tests pass
- [ ] Navigation menu shows only game-related links
- [ ] Code committed with meaningful message
