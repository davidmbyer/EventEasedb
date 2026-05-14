using System.Collections.Concurrent;

namespace EventEase.Services
{
    /// <summary>
    /// Simple in-memory session store for demo purposes. Not suitable for production.
    /// </summary>
    public class SessionService
    {
        private readonly ConcurrentDictionary<string, string> _sessions = new();

        /// <summary>
        /// Create a session token for a username.
        /// </summary>
        public string CreateSession(string username)
        {
            var token = Guid.NewGuid().ToString();
            _sessions[token] = username;
            return token;
        }

        /// <summary>
        /// Try to get the username associated with a session token.
        /// </summary>
        public bool TryGetUsername(string token, out string? username)
        {
            return _sessions.TryGetValue(token, out username);
        }

        /// <summary>
        /// Remove an existing session token.
        /// </summary>
        public void RemoveSession(string token)
        {
            _sessions.TryRemove(token, out _);
        }
    }
}
