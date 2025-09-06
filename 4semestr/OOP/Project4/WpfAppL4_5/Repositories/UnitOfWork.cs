using System.Data.SqlClient;
using System.Threading.Tasks;
using WpfAppL4_5.Repositories;

namespace WpfAppL4_5.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;

        public IGameRepository Games { get; private set; }
        public IUserRepository Users { get; private set; }

        public UnitOfWork(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();

            Games = new GameRepository(_connection, _transaction);
            Users = new UserRepository(_connection, _transaction);
        }

        public async Task<int> CompleteAsync()
        {
            try
            {
                _transaction.Commit();
                return 1;
            }
            catch
            {
                _transaction.Rollback();
                throw;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}
