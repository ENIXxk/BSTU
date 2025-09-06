
    using System;
    using System.Threading.Tasks;

    namespace WpfAppL4_5.Repositories
    {
        public interface IUnitOfWork : IDisposable
        {
            IGameRepository Games { get; }
            IUserRepository Users { get; }
            Task<int> CompleteAsync(); 
        }
    }


