using DomainLayer.Contracts;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
      abstract class BaseSpecifications<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        protected BaseSpecifications(Expression<Func<TEntity, bool>>? expression)

        {
            Criteria = expression;
            
        }
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }

        public List<Expression<Func<TEntity, object>>> IncludeExpression { get; } = [];

    

        protected void AddIclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpression.Add(includeExpression);
        }



        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        protected void AddOrderByAsc(Expression<Func<TEntity, object>> expression)  => OrderBy = expression;
            

        

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
        protected void AddOrderByDesc(Expression<Func<TEntity, object>> expression) => OrderByDescending = expression;

        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool Ispaginated { get; private set; }


        protected void ApplyPaginated(int PageSize, int PageIndex)
        {
            Ispaginated = true;
            Take = PageSize;
            Skip = (PageIndex - 1) * PageSize;
        }

    }
}
