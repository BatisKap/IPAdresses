using IPAdresses.API.DTOs;
using IPAdresses.Application.Repository;
using System;

namespace IPAdresses.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;
        public ReportService(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public async Task<List<ReportDTO>> GetCountryReports(IEnumerable<string> countryCodes)
        {
            return await _reportRepository.GetCountryReportsAsync(countryCodes);
        }
    }

    public interface IReportService
    {
        Task<List<ReportDTO>> GetCountryReports(IEnumerable<string> countryCodes);
    }
}
