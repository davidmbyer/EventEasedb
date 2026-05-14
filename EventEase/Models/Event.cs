namespace EventEase.Models
{

    /// <summary>
    /// Represents an event that users can browse and register for.
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Unique identifier for the event.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The display name of the event.
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// The scheduled date and time for the event.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Where the event will take place.
        /// </summary>
        public string Location { get; set; } = "";

        /// <summary>
        /// A short description of the event.
        /// </summary>
        public string Description { get; set; } = "";
    }

}
