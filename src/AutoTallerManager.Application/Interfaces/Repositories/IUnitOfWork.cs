namespace AutoTallerManager.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<T> Repository<T>() where T : class;
        Task<int> CommitAsync();
        Task RollbackAsync();
        void BeginTransaction();
    }
}