---
stepsCompleted: ["step-01-init", "step-02-discovery", "step-03-success", "step-04-journeys", "step-05-domain", "step-06-innovation", "step-07-project-type", "step-08-scoping", "step-09-functional", "step-10-nonfunctional", "step-11-polish", "step-12-complete"]
inputDocuments: ["_bmad-output/planning-artifacts/bmm-workflow-status.yaml"]
workflowType: 'prd'
briefCount: 0
researchCount: 0
brainstormingCount: 0
projectDocsCount: 0
classification:
  projectType: "Web Multiplayer Game"
  domain: "Gaming + Sports Entertainment + Content Creation"
  complexity: "medium-high"
  projectContext: "greenfield"
  targetAudience: "Content creators (YouTubers like Drafteados) and their audiences"
  keyFeatures: ["real-time multiplayer", "dual-mode UX", "broadcast-ready", "room-based access codes"]
---

# Product Requirements Document - Testing BMad

**Author:** Oh Gran Maestro
**Date:** 2026-01-13
**Status:** ✅ Complete

## Success Criteria

### User Success

**Content Creators (Drafteados):**
- Spectators understand rules by watching 1 round (5 minutes)
- Players complete first turn without questions
- Risk-reward decisions generate authentic reactions (change card vs. keep)
- Room setup completes in under 2 minutes
- Zero technical interruptions during 5-minute rounds

**Players:**
- Always see their player card and active stat
- Understand risk-reward of each decision
- Clear visual feedback on turn order and available actions
- Genuine reactions from drawing elite or poor players

**Spectators:**
- Real-time view of all players' cards and stats
- No confusion about game state, turns, or winner
- Broadcast-ready view integrates seamlessly with OBS

### Business Success

**MVP Validation:**
- Drafteados successfully runs weekly "3+1" segment with the game
- Tool becomes their go-to NBA card game solution
- Game is replayable week-over-week without new features

**Technical Validation:**
- Complete full 4-player game without crashes or disconnections
- Spectator view remains synchronized with player actions
- Game completes within 5-minute rounds

### Measurable Outcomes

- **Usability:** New player completes first turn within 30 seconds without questions
- **Spectator Comprehension:** New viewer understands rules after 1 round
- **Setup Speed:** Room creation to game start under 2 minutes
- **Technical Stability:** 95%+ of games complete without issues
- **Content Value:** Generates 2-3 "clip-worthy" moments per game

## Product Scope

### MVP Features (Phase 1)

**Core Mechanics:**
- 50-100 NBA players (current/historical) with 6 classic stats: PPG, RPG, APG, SPG, 3PM, FG%
- Creator selects winning stat at game start (no random selection)
- Phase 1: 3 turns of card changes per player
- Phase 2: Steal phase (force-trade with next player)
- Phase 3: Final player draws additional card, adds stats
- Final reveal eliminates lowest-stat player
- 2-4 players per game (simplified from original 2-8 vision)

**Technical Stack:**
- Blazor Server with SignalR for real-time multiplayer
- Azure Data Tables for game state persistence
- Azure App Service hosting
- .NET backend

**Dual-View System:**
- Player view: Personal card, actions, turn indicator
- Spectator view: All cards visible, broadcast-ready for OBS

**User Experience:**
- Room-based access with shareable codes (NBA-XXXX format)
- No registration required (enter name + code)
- Mobile-first responsive design
- Visual card reveals and stat comparisons
- "Play Again" functionality

### Growth Features (Phase 2)

- 5-8 player support
- Random stat selection option
- Expanded player pool (200+)
- Additional stat categories (advanced analytics)
- Game history and player statistics
- In-game chat for remote play

### Vision (Phase 3)

- Multi-sport support (NFL, MLB, Soccer)
- Custom card creation tools
- NBA API integration for live stats
- Native mobile apps
- Community-created game modes
- Twitch extension for audience participation

## User Journeys

### Miguel - Content Creator

**Setup:** Miguel prepares Thursday's Drafteados episode. Current workflow uses Excel + dice - visually boring, requires post-production. Opens email: *"NBA web game for 3+1 - Open source + Azure ready"*. Skeptical but notices "GitHub" and "Azure".

**Experience:**
- Creates room → code "NBA-7452" appears
- Calls Javi: "Enter this code"
- Javi joins from mobile in 20 seconds
- Opens `/spectate/NBA-7452` in OBS → sees both cards real-time
- Game starts → stat: "Points Per Game"
- First round: 4 minutes. Javi changes card twice. Miguel steals Javi's Jordan. Javi yells **"NOOO!"**. Miguel wins.

**Outcome:** Javi says: "Another one, but I go first!" Miguel realizes: *"We understood it without manual. Javi wants more. Spectator view is perfect for OBS."* Replies to email: *"We love it. Can we use it Thursday?"*

### Javi - Invited Player

**Setup:** Miguel sends WhatsApp: *"Go to link, enter NBA-7452, testing for Thursday"*. Javi thinks: *"Another tool? I have 5 minutes..."*

**Experience:**
- Clicks link → enters code → joins as "Javi"
- Sees card: **Kobe Bryant - 25.0 PPG**
- Round stat: "Points Per Game"
- Thinks: *"I can get better..."* → Changes to **LeBron James - 27.2 PPG**
- Keeps LeBron
- Steal phase: **"Miguel stole LeBron James"**
- Javi yells: **"NOOO!"**
- Gets **Ben Simmons - 15.9 PPG**
- Miguel wins with stolen LeBron

**Outcome:** Without thinking: **"Another one, but I go first!"** Understands game completely. Wants revenge.

### Laura - Twitch Viewer

**Setup:** Laura watches Drafteados Thursday stream. Title: *"3+1 - New NBA card game"*. Thinks: *"Let's see..."*

**Experience:**
- Sees spectator screen: 4 players, their cards visible
- Round stat: **"Three-Pointers Per Game"**
- Understands rules **by watching 1 turn**
- Sees "Phase 1: Changes (Turn 2/3)"
- Javi draws Curry (5.0 3PM) → chat explodes
- Miguel steals Curry → Chat: "OOOOHHH", "RIP JAVI"
- Laura writes: **"this is so good 😂"**

**Outcome:** Understands everything without explanation. Watches 3 rounds (15 min) without boredom. Thinks: *"I want to play with friends"*. Looks for link in description.

## Technical Architecture

### Platform Overview

**Testing BMad** is a real-time multiplayer web application built with **Blazor Server** for native SignalR integration. Designed for small-scale deployment (< 10 concurrent rooms) with focus on content creation and streaming.

### Technical Stack

- **Framework:** Blazor Server (server-side rendering + SignalR WebSocket)
- **Backend:** .NET
- **Database:** Azure Data Tables for game state persistence
- **Hosting:** Azure App Service (Basic tier target, < $50/month)
- **Real-Time:** SignalR WebSocket (fallback: Server-Sent Events, Long Polling)

### Browser Support

- **Primary:** Chromium browsers (Chrome, Edge, Opera) - last 2 versions
- **Secondary:** iOS Safari (iOS 14+) for mobile players
- **Minimum:** Modern browsers with WebSocket support
- **Not Supported:** Internet Explorer, legacy browsers

### Performance Targets

- **Load Time:** < 3 seconds initial page load; < 1 second SignalR connection
- **Animation:** 30fps for card flips/reveals (optimized for mobile battery)
- **Latency:** < 2 seconds action processing; < 1 second spectator sync
- **Capacity:** < 10 concurrent rooms, 2-4 players each, unlimited spectators

### Responsive Design

- **Desktop:** Full player + spectator views (optimized for OBS)
- **Mobile:** Player view only (touch-optimized, minimum 320px width)
- **Tablet:** Full player view with touch controls
- **Spectator View:** Fixed 16:9 aspect ratio for streaming

### Connection Management

- **Player Disconnect:** Game pauses 30 seconds for reconnection
- **Reconnection:** Restore player to current game state within 2 seconds
- **Spectator Disconnect:** No game impact, rejoin anytime

### Security & Privacy

- **Authentication:** None (room code access only)
- **Data:** Minimal (player names per session), no PII storage
- **Code:** Open source on GitHub (no secrets in client code)
- **Room Data:** Deleted after 1 hour inactivity

## MVP Scoping & Risk Strategy

### Strategic Simplifications

**Original Vision → MVP Adjustments:**
1. **Players:** 2-4 (reduced from 2-8) - simplifies turn management, UI layout, testing
2. **Stat Selection:** Creator-selected (not random) - removes logic complexity, gives host control
3. **Design:** Mobile-first responsive (single codebase for all devices)

**Resource Profile:**
- **Team:** 1-2 developers (solo viable)
- **Timeline:** Rapid MVP delivery with lean scope
- **Deployment:** Azure App Service Basic tier (< $50/month)
- **Code:** Open source on GitHub

### MVP Success Criteria

**Validation Metrics:**
- Drafteados runs one successful 3+1 episode with the tool
- 4-player game completes without crashes/disconnections
- Spectator view is broadcast-ready and clear
- New players understand gameplay within 30 seconds
- Spectators understand rules after watching 1 round
- Players want to replay immediately ("Another!" moment)

### Risk Mitigation

**Technical Risks:**
- **SignalR stability:** MVP limited to 4 players reduces complexity; test with real devices before launch; implement auto-reconnection
- **Mobile performance:** Target 30fps for battery efficiency; test on older devices (iPhone 8); reduce animation if needed
- **Azure Tables latency:** Small scale (< 10 rooms) is within capacity; load test concurrent games; fallback to Cosmos DB in Phase 2

**Market Risks:**
- **Drafteados adoption:** Include demo video in cold email; offer trial episode; not dependent on single user (open source)
- **Engagement:** Steal mechanic creates tension; test with friends/family first; iterate based on feedback

**Resource Risks:**
- **Development time:** Simplified scope enables rapid delivery; incremental milestones; launch with even simpler 2-player version if needed
- **Hosting costs:** Small scale keeps costs minimal; monitor during development; Azure Free Tier may cover MVP

**Scope Creep:**
- **Feature temptation:** This PRD defines clear boundary; ask "Is this required for Drafteados?" before adding features; backlog Phase 2/3 features

## Functional Requirements

### Room Management

- **FR1:** Any user can create a new game room
- **FR2:** System generates a unique room code in NBA-XXXX format
- **FR3:** Room creator can select the stat category for the round (PPG, RPG, APG, SPG, 3PM, FG%)
- **FR4:** Players can join an existing room using a room code
- **FR5:** Room creator can start the game when 2-4 players have joined
- **FR6:** Players can create a new round with the same players after game completion ("Play Again")
- **FR7:** System closes inactive rooms after timeout period

### Player Management

- **FR8:** Players can join a room by entering their name (no account required)
- **FR9:** Players can see the list of all players in the room
- **FR10:** Players can see the current status of each player (ready, in-turn, waiting)
- **FR11:** System automatically assigns turn order when game starts
- **FR12:** Disconnected players can reconnect and resume their position in the game
- **FR13:** System pauses game when a player disconnects
- **FR14:** System continues or ends game if disconnected player doesn't reconnect within timeout

### Game Mechanics - Card Management

- **FR15:** Each player receives a random NBA player card at game start
- **FR16:** Cards display player name, photo, and the active stat value
- **FR17:** Players can view their current card at any time
- **FR18:** Players can draw a new card from the deck during their turn (Phase 1)
- **FR19:** Players can keep their current card or change it during Phase 1
- **FR20:** Each player has exactly 3 opportunities to change cards in Phase 1
- **FR21:** System tracks remaining card changes for each player

### Game Mechanics - Game Phases

- **FR22:** Game progresses through 3 distinct phases (Card Changes, Steal, Final Draw)
- **FR23:** Phase 1 (Card Changes): Each player takes turns changing cards up to 3 times
- **FR24:** Phase 2 (Steal): Each player can force-trade their card with the next player in turn order
- **FR25:** Players in Phase 2 cannot refuse a steal
- **FR26:** Phase 3 (Final Draw): The last player in turn order draws an additional card
- **FR27:** The final player's additional card stats are added to their current card stats
- **FR28:** System automatically calculates winner based on highest stat value
- **FR29:** System identifies and displays the player with the lowest stat (eliminated player)

### Game State & Synchronization

- **FR30:** All players see whose turn it is at all times
- **FR31:** All players see which phase the game is currently in
- **FR32:** All players see the active stat for the round
- **FR33:** System synchronizes all player actions in real-time to all participants
- **FR34:** System persists game state to handle reconnections
- **FR35:** System validates player actions based on current game state and rules

### Spectator Features

- **FR36:** Spectators can join a room using the spectator URL with room code
- **FR37:** Spectators can view all players' cards in real-time
- **FR38:** Spectators can see the current game phase and turn order
- **FR39:** Spectators can see the active stat for the round
- **FR40:** Spectator view updates in real-time as game progresses
- **FR41:** Spectator view is optimized for streaming/OBS capture
- **FR42:** Multiple spectators can watch the same game simultaneously

### User Experience & Visual Feedback

- **FR43:** Players see clear visual indicators for whose turn it is
- **FR44:** Players see clear indicators for available actions (change card, keep, steal)
- **FR45:** Players see remaining card changes during Phase 1
- **FR46:** System displays card reveal animations when cards change
- **FR47:** System displays visual feedback when steals occur
- **FR48:** System displays final results with winner and eliminated player highlighted
- **FR49:** All views are responsive and work on mobile and desktop devices
- **FR50:** Player view is optimized for mobile touch interactions
- **FR51:** Card displays include player photo and highlighted stat value
- **FR52:** System provides visual feedback for all player actions (changing, keeping, stealing)

## Non-Functional Requirements

### Performance

**Response Time:**
- **NFR1:** User actions (card change, keep, steal) process and sync to all clients within 2 seconds
- **NFR2:** Initial page load completes in under 3 seconds on standard broadband connections
- **NFR3:** SignalR connection establishment completes within 1 second after page load
- **NFR4:** Spectator view updates propagate to all spectators within 1 second of player actions

**Animation Performance:**
- **NFR5:** Card reveal and flip animations maintain 30fps on target devices
- **NFR6:** UI remains responsive during animations (no blocking operations)

**Real-Time Synchronization:**
- **NFR7:** Game state changes (turn progression, card changes, steals) synchronize across all connected clients within 500ms
- **NFR8:** Turn indicator updates appear simultaneously (within 500ms variance) across all player views

**Connection Stability:**
- **NFR9:** SignalR WebSocket connections remain stable for the duration of a 5-minute game round
- **NFR10:** System automatically attempts reconnection within 5 seconds of connection loss
- **NFR11:** Game state restoration after reconnection completes within 2 seconds

### Scalability

**Concurrent Capacity:**
- **NFR12:** System supports up to 10 simultaneous game rooms
- **NFR13:** Each room supports 2-4 players plus unlimited spectators
- **NFR14:** System maintains performance targets (NFR1-NFR11) at full capacity (10 rooms, 40 players, 20 spectators)

**Resource Utilization:**
- **NFR15:** Azure deployment remains within small-scale tier costs (< $50/month) at target capacity
- **NFR16:** Application memory footprint supports deployment on Azure App Service Basic tier

**Growth Headroom:**
- **NFR17:** Architecture supports scaling to 20 concurrent rooms with configuration changes only (no code changes)

### Security & Privacy

**Data Protection:**
- **NFR18:** Game state data is scoped to room codes (no cross-room data leakage)
- **NFR19:** Room codes use sufficient entropy to prevent guessing (minimum 4-digit code = 10,000 combinations)
- **NFR20:** Inactive rooms and associated data are purged after 1 hour of inactivity

**Access Control:**
- **NFR21:** Only users with valid room codes can join a game room
- **NFR22:** Spectator access requires knowing the room code (no public room listing)

**Data Minimization:**
- **NFR23:** System collects only essential data (player names, game state) with no PII storage
- **NFR24:** No persistent user accounts or authentication data stored
- **NFR25:** Session data is temporary and deleted when room closes

**Code Security:**
- **NFR26:** Open source code contains no secrets, API keys, or credentials (Azure credentials managed via environment variables)
- **NFR27:** Client-side code contains no security-sensitive logic (validation on server)

### Reliability

**Availability:**
- **NFR28:** System maintains 95% uptime during MVP testing period
- **NFR29:** Planned maintenance windows announced to users (GitHub README)

**Fault Tolerance:**
- **NFR30:** Single player disconnect pauses game (allows reconnection) for 30 seconds
- **NFR31:** System gracefully handles player timeout (game can continue or end based on player count)
- **NFR32:** Spectator disconnects do not impact game state or other participants

**Data Integrity:**
- **NFR33:** Game state persists correctly across all phases (no state corruption)
- **NFR34:** Card deck randomization ensures fair distribution (no duplicate cards to different players)
- **NFR35:** Winner calculation is deterministic and correct based on selected stat

### Compatibility

**Browser Support:**
- **NFR36:** Full functionality on Chrome, Edge, Opera (Chromium-based, last 2 versions)
- **NFR37:** Full functionality on iOS Safari (mobile, iOS 14+)
- **NFR38:** Graceful degradation on unsupported browsers (clear message, no crashes)

**Device Support:**
- **NFR39:** Player view is fully functional on mobile devices (minimum 320px width)
- **NFR40:** Spectator view is fully functional on desktop browsers (minimum 1024px width recommended)
- **NFR41:** Touch interactions work correctly on iOS and Android devices

**Streaming Compatibility:**
- **NFR42:** Spectator view renders correctly when captured by OBS (16:9 aspect ratio recommended)
- **NFR43:** No visual artifacts or layout issues in OBS capture
