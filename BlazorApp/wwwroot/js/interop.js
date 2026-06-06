/**
 * interop.js – JS Interop module for StudentDetails.razor
 *
 * Imported lazily via:
 *   await JS.InvokeAsync<IJSObjectReference>("import", "./js/interop.js")
 *
 * The module reference is released in DisposeAsync() to avoid memory leaks.
 */

/**
 * Copies text to the system clipboard.
 * @param {string} text
 */
export async function copyToClipboard(text) {
    if (navigator.clipboard) {
        await navigator.clipboard.writeText(text);
    } else {
        // Fallback for older browsers
        const el = document.createElement("textarea");
        el.value = text;
        el.style.position = "fixed";
        el.style.opacity = "0";
        document.body.appendChild(el);
        el.select();
        document.execCommand("copy");
        document.body.removeChild(el);
    }
}
