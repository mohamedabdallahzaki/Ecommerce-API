using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IGenieRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<TEntity> GetByIdAsync(TKey Id);

        void Delete(TEntity entity);

        void Update(TEntity entity);

        Task AddAsync(TEntity entity);


        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification);

        Task<TEntity> GetByIdAsync(ISpecification<TEntity, TKey> specificatio);


        Task<int> GetCountOfProduct(ISpecification<TEntity ,TKey> specification);

    }
}
