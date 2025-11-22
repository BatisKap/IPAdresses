using IPAdresses.API.DTOs;
using IPAdresses.Application.Database;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;

namespace IPAdresses.Application.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _context;

        public ReportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReportDTO>> GetCountryReportsAsync(IEnumerable<string> countryCodes)
        {
            var sqlBuilder = new StringBuilder(@"  
               SELECT   
                   c.Name AS CountryName,   
                   COUNT(ip.IP) AS AddressesCount,   
                   MAX(ip.UpdatedAt) AS LastAddressUpdated   
               FROM   
                   Countries c  
                JOIN   
                   IPAddresses ip ON c.Id = ip.CountryId  
           ");

            if (countryCodes != null && countryCodes.Any())
            {
                var codes = string.Join(",", countryCodes.Select(code => $"'{code}'"));
                sqlBuilder.Append($"WHERE c.TwoLetterCode IN ({codes}) ");
            }

            sqlBuilder.Append("GROUP BY c.Name ORDER BY AddressesCount DESC");

            var reports = await _context
                .Database
                .SqlQueryRaw<ReportDTO>(sqlBuilder.ToString())
                .ToListAsync();

            return reports;
        }

    }
}
