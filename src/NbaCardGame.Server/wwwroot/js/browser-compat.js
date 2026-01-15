// Browser compatibility detection
window.checkBrowserCompatibility = function() {
    const ua = navigator.userAgent;
    
    // Check for Internet Explorer (unsupported)
    if (ua.indexOf('MSIE') !== -1 || ua.indexOf('Trident/') !== -1) {
        return false;
    }
    
    // Check for very old browsers (no WebSocket support)
    if (typeof WebSocket === 'undefined') {
        return false;
    }
    
    // Check for modern ES6 features
    try {
        // Test arrow functions, const/let, template literals
        eval('const test = (x) => `value: ${x}`;');
    } catch (e) {
        return false;
    }
    
    // Supported browsers:
    // - Chrome/Edge/Opera (Chromium-based)
    // - Safari (iOS 14+, macOS)
    // - Firefox (modern versions)
    
    return true;
};

// Disable right-click context menu on game elements
document.addEventListener('DOMContentLoaded', function() {
    document.addEventListener('contextmenu', function(e) {
        if (e.target.closest('.card, .player-card, .reveal-card')) {
            e.preventDefault();
        }
    });
});

// Prevent double-tap zoom on iOS
let lastTouchEnd = 0;
document.addEventListener('touchend', function(e) {
    const now = Date.now();
    if (now - lastTouchEnd <= 300) {
        e.preventDefault();
    }
    lastTouchEnd = now;
}, { passive: false });
