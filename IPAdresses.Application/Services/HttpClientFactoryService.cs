using IPAdresses.API.DTOs;
using System;
using System.Text.Json;

namespace IPAdresses.Application.Services
{
    public class HttpClientFactoryService : IHttpClientServiceImplementation
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _options;
        public HttpClientFactoryService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<InformationDTO?> Execute(string ip)
        {
            return await FetchFromIp2CServiceAsync(ip);
        }
        private async Task<InformationDTO?> FetchFromIp2CServiceAsync(string ip)
        {
            var httpClient = _httpClientFactory.CreateClient("Ip2cClient");
                
            using (var response = await httpClient.GetAsync($"{ip}"))
            {
                response.EnsureSuccessStatusCode();
                string stream = await response.Content.ReadAsStringAsync();
                var result = stream.Split(';');
                // Assuming the IP2C service returns a response like: "1;US;USA;United States"
                if (result[0] == "1")
                {
                    return new InformationDTO
                    {
                        TwoLetterCode = result[1],
                        ThreeLetterCode = result[2],
                        CountryName = result[3]
                    };
                }
            }          
            return null;
        }
    }

    public interface IHttpClientServiceImplementation
    {
        Task<InformationDTO?> Execute(string ip);
    }
}
