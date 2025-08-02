using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal static class GenerateQuery
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> Input, ISpecification<TEntity, TKey> specification) where TEntity : BaseEntity<TKey>
        {
            var Query = Input;

            if (specification.Criteria is not null)
            {
                Query = Query.Where(specification.Criteria);
            }
            if (specification.IncludeExpression is not null && specification.IncludeExpression.Count > 0)
            {
                Query = specification.IncludeExpression.Aggregate(Query, (CurrentQuery, IncludeExpression) => CurrentQuery.Include(IncludeExpression));
            } 
            if(specification.OrderBy != null)
            {
                Query = Query.OrderBy(specification.OrderBy);
            }
            if(specification.OrderByDescending != null)
            {
                Query = Query.OrderByDescending(specification.OrderByDescending);
            }
            if(specification.Ispaginated)
            {
                Query = Query.Skip(specification.Skip).Take(specification.Take);
            }
                        return Query;
        }
    }
}
