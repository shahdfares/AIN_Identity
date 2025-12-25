using AIN.Core.Entities;
using AIN.Core.Specification;
using Microsoft.EntityFrameworkCore;

namespace AIN.Infrastructure
{
    public class SpecificationEvaluator <TEntity, TKey> where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity, TKey> spec)
        {
            var query = inputQuery;                // _dbContext.Set<T>()

            // Where
            if (spec.Criteria is { })            // P => P. Id == id 
                query = query.Where(spec.Criteria);

            // Sort 
            if (spec.OrderBy is { })                          // {} => null
                query = query.OrderBy(spec.OrderBy);

            else if (spec.OrderByDes is { })
                query = query.OrderByDescending(spec.OrderByDes);

            // Pagination  [Top in database]
            if (spec.IsPaginationEnabled)
                query = query.Skip(spec.Skip).Take(spec.Take);



            // Include
            query = spec.Include.Aggregate(query, (currentQuery, inputExpression) => currentQuery.Include(inputExpression));

            foreach (var includeString in spec.IncludeStrings)
            {
                query = query.Include(includeString);
            }

            /// ThenInclude
            /// if (spec.ThenIncludes.Any())
            /// {
            ///     // This is a simplified approach - may need adjustment based on your structure
            ///     foreach (var thenInclude in spec.ThenIncludes)
            ///     {
            ///         query = query.Include(spec.Include.First()).ThenInclude(thenInclude);
            ///     }
            /// }


            return query;
        }
    }
}

