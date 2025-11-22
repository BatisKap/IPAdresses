using IPAdresses.API.DTOs;
using IPAdresses.Application.Database;
using IPAdresses.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace IPAdresses.Application.Repository
{
    public class IPAddressRepository : IIPAddressRepository
    {
        private readonly AppDbContext _context;

        public IPAddressRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Country?> GetCountry(InformationDTO latestInfo)
        {
            return await _context.Countries.FirstOrDefaultAsync(c => c.Name == latestInfo.CountryName ||
           c.TwoLetterCode == latestInfo.TwoLetterCode || c.ThreeLetterCode == latestInfo.ThreeLetterCode);
        }
        public async Task AddIpAddress(IPAddress iPAddress)
        {
            await _context.IPAddresses.AddAsync(iPAddress);
            await _context.SaveChangesAsync();
        }
        public async Task<IPAddress?> GetSingleIPAddress(string ip)
        {
            return await _context.IPAddresses.Include(x => x.Country).
                FirstOrDefaultAsync(x => x.IP == ip);
        }

        public async Task<List<IPAddress>> GetIpsInBatchAsync(int page, int batchSize)
        {
            return await _context.IPAddresses
                .Include(ip => ip.Country)
                .OrderBy(ip => ip.Id)
                .Skip(page * batchSize)
                .Take(batchSize)
                .ToListAsync();
        }

        public async Task<bool> UpdateIpInfoAsync(IPAddress ipAddress, InformationDTO latestInfo)
        {
            Country? countryInDB = await GetCountry(latestInfo);
            bool updated = false;
            if (countryInDB == null)
            {
                var newCountry = await _context.Countries.AddAsync(new Country
                {

                    Name = latestInfo.CountryName,
                    TwoLetterCode = latestInfo.TwoLetterCode,
                    ThreeLetterCode = latestInfo.ThreeLetterCode,
                    CreatedAt = DateTime.UtcNow
                });
                ipAddress.Country = newCountry.Entity;
                ipAddress.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                updated = true;
            }
            else
            {
                if (countryInDB.TwoLetterCode != latestInfo.TwoLetterCode)
                {
                    countryInDB.TwoLetterCode = latestInfo.TwoLetterCode;
                    updated = true;
                }
                if (countryInDB.ThreeLetterCode != latestInfo.ThreeLetterCode)
                {
                    countryInDB.ThreeLetterCode = latestInfo.ThreeLetterCode;
                    updated = true;
                }
                if (countryInDB.Name != latestInfo.CountryName)
                {
                    countryInDB.Name = latestInfo.CountryName;
                    updated = true;
                }
                if (countryInDB.Id != ipAddress.CountryId)
                {
                    ipAddress.CountryId = countryInDB.Id;
                    ipAddress.UpdatedAt = DateTime.UtcNow;
                    updated = true;
                }
                if (updated)
                    await _context.SaveChangesAsync();
            }

            return updated;
        }

    }
}
