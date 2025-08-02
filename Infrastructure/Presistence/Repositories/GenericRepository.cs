using DomainLayer.Contracts;
using DomainLayer.Models;
using DomainLayer.Models.OrderModule;
using Microsoft.EntityFrameworkCore;
using Presentation.Data;
using Service.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenieRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
        {
            await dbContext.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            dbContext.Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
          return await dbContext.Set<TEntity>().ToListAsync();
        }


        public void Update(TEntity entity)
        {
            dbContext.Set<TEntity>().Update(entity);
        }
        public async Task<TEntity> GetByIdAsync(TKey Id)
        {
            return await dbContext.Set<TEntity>().FindAsync(Id) ;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        {
          return await  GenerateQuery.CreateQuery(dbContext.Set<TEntity>(), specification).ToListAsync();
           
        }
        public async Task<TEntity> GetByIdAsync(ISpecification<TEntity, TKey> specification)
        {
            return await GenerateQuery.CreateQuery(dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountOfProduct(ISpecification<TEntity, TKey> specification)
        {
          
            return  await GenerateQuery.CreateQuery(dbContext.Set<TEntity>(), specification).CountAsync();
        }

       
    }
}
