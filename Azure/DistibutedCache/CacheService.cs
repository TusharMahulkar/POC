using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Net;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;

namespace Learning
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public CacheService()
        {
            var options = new RedisCacheOptions
            {
                ConfigurationOptions = new ConfigurationOptions
                {
                    EndPoints = { "DistributedRedisCache.centralindia.redis.azure.net:10000" },
                    Password = "", 
                    Ssl = true,
                    AbortOnConnectFail = true,
                    ConnectTimeout = 15000,
                    SyncTimeout = 15000,
                    AsyncTimeout = 15000,
                    ConnectRetry = 3
                },
                InstanceName = "ConsoleApp:"
            };

            _cache = new RedisCache(Options.Create(options));
        }
        

        public bool Exists(string key)
        {
            throw new NotImplementedException();
        }

        public T? Get<T>(string key)
        {
            var data = _cache.Get(key);
            if (data == null)
                return default;

            return JsonSerializer.Deserialize<T>(data);
        }

        public void Insert<T>(string key, T value, TimeSpan? expiration = null)
        {
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(value);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
            };

            _cache.Set(key, data, options);
        }

        public void Remove(string key)
        {
            throw new NotImplementedException();
        }

        public bool Update<T>(string key, Func<T, T> updateFunc, TimeSpan? expiration = null)
        {
            throw new NotImplementedException();
        }
    }
}
