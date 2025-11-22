using IPAdresses.Application.Models;
using IPAdresses.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IPAdresses.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InformationController : ControllerBase
    {

        private readonly IIpInformationService _ipInformationService;

        public InformationController(IIpInformationService ipInformationServiceService)
        {
            _ipInformationService = ipInformationServiceService;
        }
        [HttpGet("{ip}")]
        public async Task<IActionResult> GetIpInfo(string ip)
        {
            var test = await _ipInformationService.GetIpDetailsAsync(ip);
            if (test == null)
            {
                return NotFound("IP details not found");
            }

            return Ok(test);      
        }
    }
}

