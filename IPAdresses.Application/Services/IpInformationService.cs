using AutoMapper;
using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using System;

namespace IPAdresses.Application.Services
{
    public class IpInformationService : IIpInformationService
    {
        private readonly IIPAddressRepository _ipAddressRepository;
        private readonly IHttpClientServiceImplementation _serviceImplementation;
        private readonly IMapper _mapper;

        public IpInformationService(IIPAddressRepository iPAddressRepository,
            IHttpClientServiceImplementation serviceImplementation, IMapper mapper)
        {
            _ipAddressRepository = iPAddressRepository;
            _serviceImplementation = serviceImplementation;
            _mapper = mapper;
        }

        public async Task<InformationDTO> GetIpDetailsAsync(string ip)
        {

            IPAddress? cachedIpAddress = await _ipAddressRepository.GetSingleIPAddress(ip);
            if (cachedIpAddress != null)
                return _mapper.Map<InformationDTO>(cachedIpAddress);

            // If not found in cache or database, call IP2C service
            InformationDTO? ipInformation = await _serviceImplementation.Execute(ip);

            if (ipInformation != null)
            {
                Country? country = await _ipAddressRepository.GetCountry(ipInformation);
                IPAddress ipAddress = new IPAddress();
                if (country == null)
                {
                    ipAddress = new IPAddress
                    {
                        IP = ip,
                        Country = new Country
                        {
                            Name = ipInformation.CountryName,
                            ThreeLetterCode = ipInformation.ThreeLetterCode,
                            TwoLetterCode = ipInformation.TwoLetterCode
                        }
                    };
                }
                else
                {
                    ipAddress = new IPAddress
                    {
                        IP = ip,
                        CountryId = country.Id
                    };
                }
                await _ipAddressRepository.AddIpAddress(ipAddress);
            }

            return ipInformation;
        }
    }

    public interface IIpInformationService
    {
        Task<InformationDTO> GetIpDetailsAsync(string ip);
    }
}
