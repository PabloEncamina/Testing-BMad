// Blazor Debug Script
console.log('Blazor Debug Script Loaded');

window.addEventListener('load', () => {
    console.log('Page loaded');
    
    // Check if Blazor is defined
    if (typeof Blazor !== 'undefined') {
        console.log('Blazor object found:', Blazor);
    } else {
        console.error('Blazor object NOT found!');
    }
    
    // Monitor Blazor lifecycle events
    Blazor?.addEventListener?.('enhancedload', () => {
        console.log('Blazor enhanced load');
    });
    
    document.addEventListener('click', (e) => {
        console.log('Click detected on:', e.target);
    }, true);
});
