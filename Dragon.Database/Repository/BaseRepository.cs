using Microsoft.Data.SqlClient;
using System.Data;

namespace Dragon.Database.Repository
{
    /// <summary>
    /// A base repository for connecting to the database.
    /// </summary>
    public class BaseRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        protected BaseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Creates a database connection.
        /// </summary>
        protected IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// A helper function for executing transactions.
        /// </summary>
        /// <typeparam name="T">The type (T) to return.</typeparam>
        /// <param name="action">The action to call within the transaction.</param>
        /// <returns>The type (T) results.</returns>
        protected async Task<T> ExecuteTransactionAsync<T>(Func<IDbConnection, IDbTransaction, Task<T>> action)
        {
            using (IDbConnection db = CreateConnection())
            {
                db.Open();

                using (IDbTransaction transaction = db.BeginTransaction())
                {
                    try
                    {
                        T result = await action(db, transaction);

                        transaction.Commit();
                        return result;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
