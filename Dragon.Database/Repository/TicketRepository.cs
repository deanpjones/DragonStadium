using Dapper;
using Dragon.Database.Model;
using System.Data;
using System.Linq.Expressions;

#pragma warning disable IDE0063

namespace Dragon.Database.Repository
{
    /// <summary>
    /// The class for the ticket repository to fetch data from the database.
    /// </summary>
    public class TicketRepository : BaseRepository
    {
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public TicketRepository(string connectionString) : base(connectionString) { }

        /// <summary>
        /// Gets all tickets information.
        /// </summary>
        public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryAsync<Ticket>(@"SELECT T.Id, T.Name, T.Type, T.Expiry FROM dbo.[Ticket] T;");
            }
        }

        /// <summary>
        /// Gets a ticket (by Id).
        /// </summary>
        public async Task<Ticket?> GetTicketByIdAsync(int id)
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryFirstOrDefaultAsync<Ticket>(@"SELECT T.Id, T.Name, T.Type, T.Expiry FROM dbo.[Ticket] T WHERE Id = @Id;", new { Id = id });
            }
        }

        /// <summary>
        /// Gets a ticket (by Name).
        /// </summary>
        public async Task<Ticket?> GetTicketByNameAsync(string name)
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryFirstOrDefaultAsync<Ticket>(@"SELECT T.Id, T.Name, T.Type, T.Expiry FROM dbo.[Ticket] T WHERE Name = @Name;", new { Name = name });
            }
        }

        /// <summary>
        /// Gets a ticket (by custom property).
        /// </summary>
        public async Task<IEnumerable<Ticket>> GetTicketsByPropertyAsync<TValue>(Expression<Func<Ticket, TValue>> property, TValue value)
        {
            MemberExpression? member = property.Body as MemberExpression;
            if (member == null)
            {
                throw new Exception("bad property");
            }

            string column = member.Member.Name;
            string sql = @$"SELECT T.Id, T.Name, T.Type, T.Expiry FROM dbo.[Ticket] T WHERE T.{column} = @Value;";

            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryAsync<Ticket>(sql, new { Value = value });
            }
        }      
      
        /// <summary>
        /// Creates a single ticket.
        /// </summary>
        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            string sql = @"
                INSERT INTO dbo.[Ticket] 
                    (Name, Type, Expiry) 
                VALUES 
                    (@Name, @Type, @Expiry)

                SELECT CAST(SCOPE_IDENTITY() AS INT);
                ;";

            return await ExecuteTransactionAsync((db, transaction) =>
                db.QuerySingleAsync<int>(sql, ticket, transaction)
            );
        }
     
        /// <summary>
        /// Updates a single ticket.
        /// </summary>
        public async Task<int> UpdateTicketAsync(Ticket ticket)
        {
            return await UpdateTicketsAsync([ticket]);
        }

        /// <summary>
        /// Updates multiple tickets.
        /// </summary>
        public async Task<int> UpdateTicketsAsync(IEnumerable<Ticket> tickets)
        {
            string sql = @"
                UPDATE dbo.[Ticket]
                SET Name = @Name, Type = @Type, Expiry = @Expiry
                WHERE Id = @Id
                ;";

            return await ExecuteTransactionAsync((db, transaction) =>
                db.ExecuteAsync(sql, tickets, transaction)
            );
        }

        /// <summary>
        /// Deletes a single ticket (by Id).
        /// </summary>
        public async Task<int> DeleteTicketAsync(int id)
        {
            return await DeleteTicketsAsync([id]);
        }

        /// <summary>
        /// Deletes multiple tickets (by Id).
        /// </summary>
        public async Task<int> DeleteTicketsAsync(IEnumerable<int> ids)
        {
            string sql = @"DELETE FROM dbo.[Ticket] WHERE Id IN (@Ids);";

            return await ExecuteTransactionAsync((db, transaction) =>
                db.ExecuteAsync(sql, new { Ids = ids }, transaction)
            );
        }
    }
}
