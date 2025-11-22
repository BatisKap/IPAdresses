using IPAdresses.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPAdresses.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService ipInformationServiceService)
        {
            _reportService = ipInformationServiceService;
        }

        [HttpPost]
        public async Task<IActionResult> GetIpCountryReport([FromBody] string[]? countryCodes)
        {
            var report = await _reportService.GetCountryReports(countryCodes);
            return Ok(report);
        }
    }
}
