using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using System;

namespace IPAdresses.Application.Repository
{
    public interface IIPAddressRepository
    {
        Task<Country?> GetCountry(InformationDTO latestInfo);
        Task AddIpAddress(IPAddress iPAddress);
        Task<IPAddress?> GetSingleIPAddress(string ip);
        Task<List<IPAddress>> GetIpsInBatchAsync(int page, int batchSize);
        Task<bool> UpdateIpInfoAsync(IPAddress ip, InformationDTO latestInfo);
    }
}
