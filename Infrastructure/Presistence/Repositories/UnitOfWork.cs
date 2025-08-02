using DomainLayer.Contracts;
using DomainLayer.Models;
using Presentation.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public IGenieRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var typeName = typeof(TEntity).Name;
            if(_repositories.TryGetValue(typeName, out object? value)) 
                return (IGenieRepository<TEntity, TKey>)value;
            else
            {
                var Repo = new GenericRepository<TEntity, TKey>(_dbContext);

                _repositories[typeName] = Repo;

                return Repo;
            }
        }

        public async Task<int> SaveChangeAsync() =>  await _dbContext.SaveChangesAsync();
        
    }
}
