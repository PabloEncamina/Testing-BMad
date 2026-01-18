/**
 * Copy text to clipboard using the Clipboard API
 * @param {string} text - The text to copy
 * @returns {Promise<{success: boolean, error?: string}>}
 */
window.copyToClipboard = async (text) => {
    try {
        await navigator.clipboard.writeText(text);
        return { success: true };
    } catch (err) {
        console.error('Failed to copy to clipboard:', err);
        return { success: false, error: err.message };
    }
};
