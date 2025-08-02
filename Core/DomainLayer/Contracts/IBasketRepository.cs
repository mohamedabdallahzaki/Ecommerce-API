using DomainLayer.Models.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IBasketRepository
    {
      Task<CustomerBasket?> GetCustomerBasketAysnc(string Id);

      Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket , TimeSpan? LiveTime = null);

      Task<bool>  DeleteBasketAsync(string Id);


    }
}
