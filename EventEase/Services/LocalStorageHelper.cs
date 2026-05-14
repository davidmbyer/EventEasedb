using Microsoft.JSInterop;

namespace EventEase.Services
{
    /// <summary>
    /// Simple wrapper for browser localStorage via JSInterop. Swallows JS exceptions for resiliency in demo.
    /// </summary>
    public class LocalStorageHelper
    {
        private readonly IJSRuntime _js;
        public LocalStorageHelper(IJSRuntime js) => _js = js;

        /// <summary>
        /// Store a string value in localStorage under the given key.
        /// </summary>
        public async ValueTask SetItemAsync(string key, string value)
        {
            try
            {
                await _js.InvokeVoidAsync("localStorage.setItem", key, value);
            }
            catch
            {
                // Swallow errors; in production consider logging via ILogger
            }
        }

        /// <summary>
        /// Retrieve a string value from localStorage. Returns null when not found or when JS interop fails.
        /// </summary>
        public async ValueTask<string?> GetItemAsync(string key)
        {
            try
            {
                return await _js.InvokeAsync<string?>("localStorage.getItem", key);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Remove an item from localStorage.
        /// </summary>
        public async ValueTask RemoveItemAsync(string key)
        {
            try
            {
                await _js.InvokeVoidAsync("localStorage.removeItem", key);
            }
            catch
            {
                // ignore
            }
        }
    }
}
