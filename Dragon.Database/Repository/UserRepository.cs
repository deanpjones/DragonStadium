#pragma warning disable IDE0063

using Dapper;
using Dragon.Database.Model;
using System.Data;

namespace Dragon.Database.Repository
{
    /// <summary>
    /// The class for the user repository to fetch data from the database.
    /// </summary>
    public class UserRepository : BaseRepository
    {
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public UserRepository(string connectionString) : base(connectionString) { }

        /// <summary>
        /// Gets all users information.
        /// </summary>
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryAsync<User>(@"SELECT U.Id, U.Email, U.PasswordHash, U.Role FROM dbo.[User] U;");
            }
        }

        /// <summary>
        /// Gets a user (by Id).
        /// </summary>
        public async Task<User?> GetUserByIdAsync(int id)
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryFirstOrDefaultAsync<User>(@"SELECT U.Id, U.Email, U.PasswordHash, U.Role FROM dbo.[User] U WHERE Id = @Id;", new { Id = id });
            }
        }

        /// <summary>
        /// Gets a user (by Email).
        /// </summary>
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using (IDbConnection db = CreateConnection())
            {
                return await db.QueryFirstOrDefaultAsync<User>(@"SELECT U.Id, U.Email, U.PasswordHash, U.Role FROM dbo.[User] U WHERE Email = @Email;", new { Email = email });
            }
        }

        /// <summary>
        /// Creates a user and returns it's Id.
        /// </summary>
        public async Task<int> CreateUserAsync(User user)
        {
            string sql = @"
                INSERT INTO dbo.[User] 
                    (Email, Password, PasswordHash, Role) 
                VALUES 
                    (@Email, @Password, @PasswordHash, @Role);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";

            return await ExecuteTransactionAsync((db, transaction) =>
                db.QuerySingleAsync<int>(sql, user, transaction)
            );
        }

        /// <summary>
        /// Deletes a user (by Id).
        /// </summary>
        public async Task<int> DeleteUserAsync(int id)
        {
            string sql = @"DELETE FROM dbo.[User] WHERE Id = @Id;";

            return await ExecuteTransactionAsync((db, transaction) =>
                db.ExecuteAsync(sql, new { Id = id }, transaction)
            );
        }
    }
}
