using Microsoft.Extensions.Caching.Memory;
using System;

namespace IPAdresses.Application.Services
{
    public class MemoryCacheAdapter : ICache
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheAdapter(IMemoryCache cache)
        {
            _cache = cache;
        }

        public bool TryGetValue<TItem>(object key, out TItem value)
        {
            return _cache.TryGetValue(key, out value);
        }

        public void Set<TItem>(object key, TItem value, TimeSpan expiration)
        {
            _cache.Set(key, value, expiration);
        }

        public void Remove(object key)
        {
            _cache.Remove(key);
        }
    }
    public interface ICache
    {
        bool TryGetValue<TItem>(object key, out TItem value);
        void Set<TItem>(object key, TItem value, TimeSpan expiration);
        void Remove(object key);
    }

}
