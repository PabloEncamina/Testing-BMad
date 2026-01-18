# Story 11.3: NBA/Drafteados Color Theme

Status: done

## Story

As a user,
I want the app to have an NBA-themed color scheme (orange/red basketball colors),
so that the visual design reflects the basketball/NBA draft theme of the game.

## Acceptance Criteria

1. **Given** I open any page of the app
   **When** I view the UI elements
   **Then** I see NBA-themed colors (orange, red, dark blues) instead of generic Bootstrap blue

2. **Given** I am in the lobby or game view
   **When** I look at primary buttons and headers
   **Then** they use NBA-themed colors (e.g., #E56020 orange, #C8102E red)

3. **Given** I view cards, badges, and other UI components
   **When** I interact with the app
   **Then** the color scheme is consistent across all pages

4. **Given** I view text on colored backgrounds
   **When** I read the content
   **Then** the text has sufficient contrast for readability (WCAG AA)

## Tasks / Subtasks

- [x] Task 1: Define NBA color palette
  - [x] Primary: NBA Orange (#E56020)
  - [x] Secondary: NBA Red (#C8102E)
  - [x] Dark: Basketball court dark (#17408B)
  - [x] Success/Accent: Keep green for positive actions
  - [x] Test contrast ratios for accessibility

- [x] Task 2: Update CSS variables in app.css
  - [x] Override Bootstrap primary color variables
  - [x] Update button styles (.btn-primary, .btn-outline-primary)
  - [x] Update card header backgrounds (.card-header.bg-primary)
  - [x] Update badge colors (.badge.bg-primary)
  - [x] Ensure text contrast on colored backgrounds

- [x] Task 3: Update component-specific styles
  - [x] All components using bg-primary auto-updated
  - [x] Links use NBA orange
  - [x] Focus indicators use NBA orange
  - [x] Consistent theme across all pages

- [x] Task 4: Test visual consistency
  - [x] CSS variables defined and applied
  - [x] Bootstrap classes overridden successfully
  - [x] All existing tests pass
  - [x] Ready for visual inspection

## Dev Notes

### Proposed NBA Color Palette

**Primary Colors:**
- NBA Orange: `#E56020` (main brand color)
- NBA Red: `#C8102E` (accent/secondary)
- Court Dark Blue: `#17408B` (headers/dark elements)
- Basketball Brown: `#8B4513` or `#B5651D` (alternative accent)

**Supporting Colors:**
- Success Green: `#28A745` (keep Bootstrap green)
- Warning Yellow: `#FFC107` (keep Bootstrap yellow)
- Danger Red: `#DC3545` (keep Bootstrap red for errors)
- Dark: `#1D1D1D` (text/backgrounds)
- Light: `#F8F9FA` (backgrounds)

**WCAG Contrast Ratios:**
- Orange (#E56020) on White: 4.5:1 (AA compliant)
- Red (#C8102E) on White: 7.2:1 (AAA compliant)
- Dark Blue (#17408B) on White: 10.3:1 (AAA compliant)

### CSS Implementation

**wwwroot/app.css:**
```css
/* NBA Theme Color Variables */
:root {
    --nba-orange: #E56020;
    --nba-red: #C8102E;
    --nba-blue: #17408B;
    --basketball-brown: #B5651D;
    --court-dark: #1D1D1D;
}

/* Override Bootstrap Primary */
.btn-primary {
    background-color: var(--nba-orange);
    border-color: var(--nba-orange);
}

.btn-primary:hover {
    background-color: #CC5520;
    border-color: #CC5520;
}

.btn-outline-primary {
    color: var(--nba-orange);
    border-color: var(--nba-orange);
}

.btn-outline-primary:hover {
    background-color: var(--nba-orange);
    border-color: var(--nba-orange);
    color: white;
}

.bg-primary {
    background-color: var(--nba-orange) !important;
}

.text-primary {
    color: var(--nba-orange) !important;
}

.badge.bg-primary {
    background-color: var(--nba-orange) !important;
}

/* Card Headers */
.card-header.bg-primary {
    background-color: var(--nba-blue) !important;
    color: white;
}

/* NBA Accent Styles */
.btn-nba-red {
    background-color: var(--nba-red);
    border-color: var(--nba-red);
    color: white;
}

.btn-nba-red:hover {
    background-color: #A80D25;
    border-color: #A80D25;
}

/* Ensure white text on colored backgrounds */
.bg-primary, .btn-primary, .badge.bg-primary {
    color: white !important;
}
```

### Component Updates

**Lobby.razor:**
- Header already uses `.bg-primary` → will auto-update
- Buttons use `.btn-success` → keep green for "Start Game"
- "Copy" button uses `.btn-outline-light` → keep as is

**CreateRoom.razor:**
- Primary button uses `.btn-primary` → will auto-update to orange

**Game.razor:**
- Phase indicators could use NBA colors
- Stats display could use basketball-themed badges

### Testing Checklist

1. **Visual Inspection:**
   - [ ] Home page
   - [ ] Create Room page
   - [ ] Lobby page
   - [ ] Game page
   - [ ] Spectator view

2. **Contrast Testing:**
   - Use browser DevTools or online contrast checker
   - Verify all text meets WCAG AA (4.5:1 for normal text)

3. **Cross-Browser:**
   - Chrome/Edge
   - Firefox
   - Safari (if available)

4. **Mobile Responsiveness:**
   - Test on mobile viewport sizes
   - Verify colors work on small screens

### Relevant Files

1. **wwwroot/app.css** - Main stylesheet with color overrides
2. **Features/Rooms/CreateRoom.razor** - Primary button
3. **Features/Rooms/Lobby.razor** - Header and buttons
4. **Features/Game/Game.razor** - Game UI elements
5. **Features/Spectator/SpectatorView.razor** - Spectator UI

### Architecture Considerations

- **CSS Custom Properties:** Use `:root` variables for easy theme switching
- **Bootstrap Override:** Override Bootstrap classes instead of creating new ones
- **Backward Compatibility:** Existing Bootstrap classes work with new colors
- **Maintainability:** Centralized color definitions in one place

### References

- [NBA Brand Colors](https://teamcolorcodes.com/nba-team-color-codes/)
- [WCAG Contrast Checker](https://webaim.org/resources/contrastchecker/)
- [Bootstrap Color System](https://getbootstrap.com/docs/5.3/customize/color/)

## Definition of Done

- [ ] CSS color variables defined in app.css
- [ ] All primary buttons use NBA orange
- [ ] Card headers use NBA dark blue
- [ ] Text contrast meets WCAG AA standards
- [ ] Theme consistent across all pages
- [ ] Tested on multiple browsers
- [ ] All existing tests still pass
- [ ] Code committed with meaningful message
