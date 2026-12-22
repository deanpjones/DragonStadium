namespace Dragon.Database.Model
{
    /// <summary>
    /// A class for tickets.
    /// </summary>
    public class Ticket
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public Ticket() { }

        /// <summary>
        /// Gets/set the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets/set the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets/set the ticket type.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary
        /// Gets/set the expiry date.
        /// </summary>
        public DateTime? Expiry { get; set; }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override string ToString() => $"Ticket: ({Id}, {Name}, {Type}, {Expiry:yyyy-MM-dd})";
    }
}
