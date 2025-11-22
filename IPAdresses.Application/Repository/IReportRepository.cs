using IPAdresses.API.DTOs;
using System;

namespace IPAdresses.Application.Repository
{
    public interface IReportRepository
    {
        Task<List<ReportDTO>> GetCountryReportsAsync(IEnumerable<string> countryCodes);
    }
}
