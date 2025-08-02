using DomainLayer.Contracts;
using DomainLayer.Models.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
    {
        public readonly IDatabase _database = connection.GetDatabase();
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? LiveTime = null)
        {
            var Basket = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id, Basket, LiveTime = TimeSpan.FromDays(30));
            if (result)
                return await GetCustomerBasketAysnc(basket.Id);
            else
                return null;
        }

        public async Task<bool> DeleteBasketAsync(string Id)
        {
           return await  _database.KeyDeleteAsync(Id);
        }

        public async Task<CustomerBasket?> GetCustomerBasketAysnc(string Id)
        {
            var Basket = await _database.StringGetAsync(Id);
            if (Basket.IsNullOrEmpty)
                return null;
            else
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
        }
    }
}
