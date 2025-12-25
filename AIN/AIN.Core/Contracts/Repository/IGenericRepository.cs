using AIN.Core.Entities;
using AIN.Core.Specification;
using System.Linq.Expressions;

namespace AIN.Core.Contracts.Repository
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(bool WithTracking = false);
        Task<IReadOnlyList<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate, bool WithTracking = false);
        Task<IReadOnlyList<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity, TKey> spec);
        Task<TEntity?> GetEntityWithSpecs(ISpecification<TEntity, TKey> spec);
        Task<TEntity?> GetEntityAsync(TKey id);
        Task<int> GetCount(ISpecification<TEntity, TKey> spec);
        Task AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
