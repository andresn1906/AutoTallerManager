using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace AutoTallerManager.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AutoTallerDbContext _dbContext;
        private IDbContextTransaction? _transaction;
        private bool _disposed = false;

        public UnitOfWork(AutoTallerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            return new GenericRepository<T>(_dbContext);
        }

        public async Task<int> CommitAsync()
        {
            if (_transaction != null)
            {
                try
                {
                    var result = await _dbContext.SaveChangesAsync();
                    await _transaction.CommitAsync();
                    return result;
                }
                catch
                {
                    await _transaction.RollbackAsync();
                    throw;
                }
                finally
                {
                    _transaction?.Dispose();
                    _transaction = null;
                }
            }
            else
            {
                return await _dbContext.SaveChangesAsync();
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void BeginTransaction()
        {
            _transaction = _dbContext.Database.BeginTransaction();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction?.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}