using Dragon.Database.Model;
using Dragon.Database.Repository;
using System.Linq.Expressions;

namespace Dragon.Core.Services
{
    /// <summary>
    /// A class for the ticket service.
    /// </summary>
    public class TicketService
    {
        private readonly TicketRepository _dbTicket;

        /// <summary>
        /// Constructor.
        /// </summary>
        public TicketService(TicketRepository repoTicket)
        {
            _dbTicket = repoTicket;
        }

        /// <summary>
        /// Gets all tickets information.
        /// </summary>
        public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        {
            return await _dbTicket.GetAllTicketsAsync();
        }

        /// <summary>
        /// Gets a ticket (by Id).
        /// </summary>
        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            return await _dbTicket.GetTicketByIdAsync(id);
        }

        /// <summary>
        /// Gets a ticket (by Name).
        /// </summary>
        public async Task<Ticket?> GetTicketByNameAsync(string name)
        {
            return await _dbTicket.GetTicketByNameAsync(name);
        }

        /// <summary>
        /// Gets a ticket (by custom property).
        /// </summary>
        public async Task<IEnumerable<Ticket>> GetTicketsByPropertyAsync<TValue>(Expression<Func<Ticket, TValue>> property, TValue value)
        {
            return await _dbTicket.GetTicketsByPropertyAsync(property, value);
        }           

        /// <summary>
        /// Creates a single ticket.
        /// </summary>
        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            return await _dbTicket.CreateTicketAsync(ticket);
        }

        /// <summary>
        /// Updates a single ticket.
        /// </summary>
        public async Task<int> UpdateTicketAsync(Ticket ticket)
        {
            return await _dbTicket.UpdateTicketAsync(ticket);
        }

        /// <summary>
        /// Updates multiple tickets.
        /// </summary>
        public async Task<int> UpdateTicketsAsync(IEnumerable<Ticket> tickets)
        {
            return await _dbTicket.UpdateTicketsAsync(tickets);
        }

        /// <summary>
        /// Deletes a single ticket (by Id).
        /// </summary>
        public async Task<int> DeleteTicketAsync(int id)
        {
            return await _dbTicket.DeleteTicketAsync(id);
        }

        /// <summary>
        /// Deletes multiple tickets (by Id).
        /// </summary>
        public async Task<int> DeleteTicketsAsync(IEnumerable<int> ids)
        {
            return await _dbTicket.DeleteTicketsAsync(ids);
        }

    }
}
