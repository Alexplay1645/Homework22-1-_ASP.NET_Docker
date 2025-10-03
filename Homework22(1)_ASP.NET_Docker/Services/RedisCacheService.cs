using StackExchange.Redis;
using System.Text.Json;

namespace Homework22_1__ASP.NET_Docker.Services
{
    public class RedisCacheService
    {
        private readonly IDatabase _db;
        public long Hits { get; private set; } = 0;
        public long Misses { get; private set; } = 0;

        public RedisCacheService(IConnectionMultiplexer mux)
        {
            _db = mux.GetDatabase();
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var val = await _db.StringGetAsync(key);
            if (!val.HasValue)
            {
                Misses++;
                return default;
            }
            Hits++;
            return JsonSerializer.Deserialize<T>(val!);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
        {
            var json = JsonSerializer.Serialize(value);
            await _db.StringSetAsync(key, json, ttl);
        }

        public async Task RemoveAsync(string key)
        {
            await _db.KeyDeleteAsync(key);
        }

        public (long hits, long misses) Stats() => (Hits, Misses);
    }
}
