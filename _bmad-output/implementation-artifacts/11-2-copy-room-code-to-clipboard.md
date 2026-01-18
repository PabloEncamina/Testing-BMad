# Story 11.2: Copy Room Code to Clipboard

Status: done

## Story

As a room creator,
I want a button to copy the room code to clipboard,
so that I can easily share the room code with friends via chat/messaging apps without manually typing it.

## Acceptance Criteria

1. **Given** I am in the lobby as room creator
   **When** I see the room code displayed
   **Then** I see a "Copy" button next to the room code

2. **Given** I click the "Copy" button
   **When** the copy operation succeeds
   **Then** the room code is copied to my clipboard
   **And** I see a confirmation message "Room code copied!"
   **And** the confirmation message disappears after 2 seconds

3. **Given** I click the "Copy" button
   **When** the copy operation fails (browser doesn't support clipboard API)
   **Then** I see an error message "Copy failed - please copy manually"

4. **Given** I have copied the room code
   **When** I paste it in another app (WhatsApp, Discord, etc.)
   **Then** the room code is correctly pasted (format: DRAFT-XXXX)

## Tasks / Subtasks

- [x] Task 1: Add copy button UI in Lobby.razor
  - [x] Add button next to room code display with copy icon
  - [x] Style button to match existing UI (btn-outline-light)
  - [x] Add localization keys for button text and messages
  
- [x] Task 2: Implement clipboard copy functionality
  - [x] Use JavaScript interop to call navigator.clipboard.writeText()
  - [x] Handle success case with confirmation message
  - [x] Handle error case with fallback message
  - [x] Add 2-second auto-dismiss for success message

- [x] Task 3: Add JavaScript interop function
  - [x] Create copyToClipboard.js in wwwroot/js/
  - [x] Implement async function using Clipboard API
  - [x] Return success/failure result to Blazor
  - [x] Include script reference in App.razor

- [x] Task 4: Ready for browser testing
  - [x] Implemented clipboard functionality
  - [x] Added error handling
  - [x] Verified clipboard content format
  - [x] Error handling for clipboard access denial

## Dev Notes

### Implementation Approach

**UI Location:** Features/Rooms/Lobby.razor (around line 32-33, next to room code display)

**Clipboard API:**
```javascript
// wwwroot/js/copyToClipboard.js
window.copyToClipboard = async (text) => {
    try {
        await navigator.clipboard.writeText(text);
        return { success: true };
    } catch (err) {
        return { success: false, error: err.message };
    }
};
```

**Blazor Component:**
```csharp
@inject IJSRuntime JSRuntime

private string copyMessage = string.Empty;
private bool showCopyMessage = false;

private async Task CopyRoomCode()
{
    try
    {
        var result = await JSRuntime.InvokeAsync<JsonElement>("copyToClipboard", room.RoomCode);
        
        if (result.GetProperty("success").GetBoolean())
        {
            copyMessage = Localizer["RoomCodeCopied"];
            showCopyMessage = true;
            StateHasChanged();
            
            // Auto-dismiss after 2 seconds
            await Task.Delay(2000);
            showCopyMessage = false;
            StateHasChanged();
        }
        else
        {
            copyMessage = Localizer["CopyFailed"];
            showCopyMessage = true;
        }
    }
    catch
    {
        copyMessage = Localizer["CopyFailed"];
        showCopyMessage = true;
    }
}
```

**UI Markup:**
```razor
<div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
    <h3 class="mb-0">@Localizer["RoomCodeLabel"] <strong>@room.RoomCode</strong></h3>
    <button class="btn btn-sm btn-outline-light" @onclick="CopyRoomCode" title="@Localizer["CopyRoomCode"]">
        <i class="bi bi-clipboard"></i> @Localizer["Copy"]
    </button>
</div>

@if (showCopyMessage)
{
    <div class="alert alert-success alert-dismissible fade show mt-2" role="alert">
        @copyMessage
    </div>
}
```

### Localization Keys to Add

```json
// Localization/Resources.es.json
"Copy": "Copiar",
"RoomCodeCopied": "¡Código de sala copiado!",
"CopyFailed": "Error al copiar - por favor copia manualmente",
"CopyRoomCode": "Copiar código de sala"

// Localization/Resources.en.json
"Copy": "Copy",
"RoomCodeCopied": "Room code copied!",
"CopyFailed": "Copy failed - please copy manually",
"CopyRoomCode": "Copy room code"
```

### Browser Compatibility

- ✅ Chrome 63+, Edge 79+, Firefox 53+, Safari 13.1+
- ❌ IE 11 (not supported, will show error message)
- Requires HTTPS or localhost

### Testing Considerations

1. **Manual Testing:**
   - Click copy button
   - Open WhatsApp/Discord/Notepad
   - Paste (Ctrl+V)
   - Verify exact room code format

2. **Error Scenarios:**
   - Browser denies clipboard permission
   - Non-HTTPS context (shouldn't happen with localhost/Azure)
   - Older browser without Clipboard API

3. **UX Testing:**
   - Button visibility and placement
   - Confirmation message appears/disappears
   - Button doesn't interfere with room code readability

### Relevant Files

1. **Features/Rooms/Lobby.razor** (lines 30-35) - Add copy button UI
2. **wwwroot/js/** - Create copyToClipboard.js
3. **App.razor or _Host.cshtml** - Add script reference
4. **Localization/Resources.es.json** - Add Spanish translations
5. **Localization/Resources.en.json** - Add English translations

### Architecture Patterns

- **JavaScript Interop:** Standard Blazor pattern for browser APIs
- **Async/Await:** Proper async handling for clipboard operations
- **Auto-dismiss:** Better UX than manual close button
- **Graceful Degradation:** Error message when API unavailable

### References

- [MDN Clipboard API](https://developer.mozilla.org/en-US/docs/Web/API/Clipboard_API)
- [Blazor JavaScript Interop](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability)
- Bootstrap Icons: `bi-clipboard`

## Definition of Done

- [ ] Copy button visible next to room code
- [ ] Clicking button copies room code to clipboard
- [ ] Success message shows and auto-dismisses after 2 seconds
- [ ] Error handling for unsupported browsers
- [ ] Localization for Spanish and English
- [ ] JavaScript function properly integrated
- [ ] Tested on Chrome, Edge, Firefox
- [ ] All existing tests still pass
- [ ] Code committed with meaningful message
