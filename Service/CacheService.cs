using DomainLayer.Contracts;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class CacheService(ICacheRepository repository) : ICacheService
    {

        public async Task<string?> GetAsync(string Cache)
        {
            return await repository.GetAsync(Cache);
        }

        public async Task SetAsync(string Key, object Value, TimeSpan TimeToLive)
        {
            var CacheValue = JsonSerializer.Serialize(Value);
            await repository.SetAsync(Key, CacheValue,TimeToLive);

        }
    }
}
