using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using System;

namespace IPAdresses.Application.Services
{
    public class IPCacheService : IIPAddressRepository
    {
        private readonly ICache _cache;
        private readonly IIPAddressRepository _decorated;
        private const string CachePrefix = "ip_";

        public IPCacheService(ICache cache, IIPAddressRepository decorated)
        {
            _cache = cache;
            _decorated = decorated;
        }

        public async Task AddIpAddress(IPAddress iPAddress)
        {
            await _decorated.AddIpAddress(iPAddress);
            _cache.Set(CachePrefix + iPAddress.IP, iPAddress, TimeSpan.FromHours(1));
        }

        public async Task<IPAddress?> GetSingleIPAddress(string ip)
        {
            if (_cache.TryGetValue(CachePrefix + ip, out IPAddress cachedIpAddress))
                return cachedIpAddress;

            var ipAddress = await _decorated.GetSingleIPAddress(ip);
            if (ipAddress != null)
                _cache.Set(CachePrefix + ip, ipAddress, TimeSpan.FromHours(1));

            return ipAddress;
        }

        public async Task<bool> UpdateIpInfoAsync(IPAddress ip, InformationDTO latestInfo)
        {
            bool updated = await _decorated.UpdateIpInfoAsync(ip, latestInfo);
            if (updated)
                _cache.Remove(CachePrefix + ip.IP);

            return updated;
        }

        public Task<List<IPAddress>> GetIpsInBatchAsync(int page, int batchSize)
        {
            return _decorated.GetIpsInBatchAsync(page, batchSize);
        }

        public Task<Country?> GetCountry(InformationDTO latestInfo)
        {
            return _decorated.GetCountry(latestInfo);
        }
    }
}
