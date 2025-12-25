using AIN.Core.Contracts.Repository;
using AIN.Core.Entities;
using AIN.Infrastructure.Data.Repository;
using System.Collections.Concurrent;

namespace AIN.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ConcurrentDictionary <string, object> _repository;
        private readonly AINDbContext _dbContext;

        public UnitOfWork(AINDbContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new ();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>
            where TKey : IEquatable<TKey>   
        {
           return (IGenericRepository<TEntity, TKey>) _repository.GetOrAdd(typeof(TEntity).Name, new GenericRepository<TEntity, TKey>(_dbContext));
        }

        public async Task<int> CompleteAsync()
                 => await _dbContext.SaveChangesAsync();

        public ValueTask DisposeAsync()
                 => _dbContext.DisposeAsync();
    }
}
