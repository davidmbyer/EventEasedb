using EventEase.Models;
using System.Collections.Concurrent;

namespace EventEase.Services
{
    /// <summary>
    /// Tracks attendance per event in-memory. Thread-safe for demo purposes only.
    /// </summary>
    public class AttendanceService
    {
        // eventId -> set of emails
        private readonly ConcurrentDictionary<int, ConcurrentDictionary<string, DateTime>> _attendance = new();

        /// <summary>
        /// Mark attendance for the specified event using the provided email as the attendee identifier.
        /// </summary>
        public void MarkAttendance(int eventId, string email)
        {
            var dict = _attendance.GetOrAdd(eventId, _ => new ConcurrentDictionary<string, DateTime>());
            dict[email] = DateTime.UtcNow;
        }

        /// <summary>
        /// Returns a read-only snapshot of attendance for the given event.
        /// </summary>
        public IReadOnlyDictionary<string, DateTime> GetAttendanceForEvent(int eventId)
        {
            if (_attendance.TryGetValue(eventId, out var dict))
            {
                return dict.ToDictionary(kv => kv.Key, kv => kv.Value);
            }
            return new Dictionary<string, DateTime>();
        }

        /// <summary>
        /// Returns the number of unique attendees recorded for the event.
        /// </summary>
        public int GetCount(int eventId)
        {
            if (_attendance.TryGetValue(eventId, out var dict))
                return dict.Count;
            return 0;
        }
    }
}
