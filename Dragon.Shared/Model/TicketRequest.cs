namespace Dragon.API.Model
{
    /// <summary>
    /// A class for ticket requests.
    /// </summary>
    public class TicketRequest
    {
        /// <summary>
        /// Gets/sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets/sets the type.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets/sets the expiry.
        /// </summary>
        public DateTime Expiry { get; set; }
    }

}
