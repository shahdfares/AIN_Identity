using AIN.Core.Entities;
using System.Linq.Expressions;

namespace AIN.Core.Specification
{
    public class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; set; } = null;
        public List<Expression<Func<TEntity, object>>> Include { get; set; } = new List<Expression<Func<TEntity, object>>>();
        public List<string> IncludeStrings { get; } = new();
        public int Skip { get ; set ; }
        public int Take { get ; set ; }
        public bool IsPaginationEnabled { get ; set ; }
        public Expression<Func<TEntity, object>> OrderBy { get; set; } = null!;
        public Expression<Func<TEntity, object>> OrderByDes { get; set; } = null!;


        public BaseSpecification()
        {
            // set Criteria null
            // Include = new List<Expression<Func<T, object>>> ();
        }

        public BaseSpecification(Expression<Func<TEntity, bool>>? criteria)
        {
            Criteria = criteria;
            // Include = new List<Expression<Func<T, object>>>();
        }

      
        public void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        public void AddOrderByDes(Expression<Func<TEntity, object>> orderByDesExpression)
        {
            OrderByDes = orderByDesExpression;
        }

        public void ApplyPagination(int skip, int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }
    }
}
