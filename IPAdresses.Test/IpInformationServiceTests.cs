using AutoMapper;
using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using IPAdresses.Application.Services;
using Moq;
using System;

namespace IPAdresses.Test
{
    public class IpInformationServiceTests
    {
        private readonly Mock<IIPAddressRepository> _ipAddressRepositoryMock;
        private readonly Mock<IHttpClientServiceImplementation> _httpClientServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly IpInformationService _ipInformationService;

        public IpInformationServiceTests()
        {
            _ipAddressRepositoryMock = new Mock<IIPAddressRepository>();
            _httpClientServiceMock = new Mock<IHttpClientServiceImplementation>();
            _mapperMock = new Mock<IMapper>();

            _ipInformationService = new IpInformationService(
                _ipAddressRepositoryMock.Object,
                _httpClientServiceMock.Object,
                _mapperMock.Object
            );
        }

        [Fact]
        public async Task GetIpDetailsAsync_ShouldReturnDetails_WhenIpExistsInRepository()
        {
            // Arrange
            string testIp = "192.168.0.1";
            var ipAddress = new IPAddress
            {
                IP = testIp,
                Country = new Country { Name = "United States", TwoLetterCode = "US", ThreeLetterCode = "USA" }
            };
            var expectedDto = new InformationDTO { CountryName = "United States", TwoLetterCode = "US", ThreeLetterCode = "USA" };

            _ipAddressRepositoryMock.Setup(repo => repo.GetSingleIPAddress(testIp))
                .ReturnsAsync(ipAddress);

            _mapperMock.Setup(mapper => mapper.Map<InformationDTO>(ipAddress))
                .Returns(expectedDto);

            // Act
            var result = await _ipInformationService.GetIpDetailsAsync(testIp);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDto.CountryName, result.CountryName);
            _ipAddressRepositoryMock.Verify(repo => repo.GetSingleIPAddress(testIp), Times.Once);
        }

        [Fact]
        public async Task GetIpDetailsAsync_ShouldCallIp2CService_WhenIpNotFoundInRepository()
        {
            // Arrange
            string testIp = "192.168.0.1";
            var ip2cResult = new InformationDTO
            {
                CountryName = "Germany",
                TwoLetterCode = "DE",
                ThreeLetterCode = "DEU"
            };

            _ipAddressRepositoryMock.Setup(repo => repo.GetSingleIPAddress(testIp))
                .ReturnsAsync((IPAddress)null);

            _httpClientServiceMock.Setup(service => service.Execute(testIp))
                .ReturnsAsync(ip2cResult);

            _ipAddressRepositoryMock.Setup(repo => repo.GetCountry(ip2cResult))
                .ReturnsAsync((Country)null); // Simulate country not found

            // Act
            var result = await _ipInformationService.GetIpDetailsAsync(testIp);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Germany", result.CountryName);
            _httpClientServiceMock.Verify(service => service.Execute(testIp), Times.Once);
            _ipAddressRepositoryMock.Verify(repo => repo.AddIpAddress(It.IsAny<IPAddress>()), Times.Once);
        }

        [Fact]
        public async Task GetIpDetailsAsync_ShouldAddNewIp_WhenCountryFoundInRepository()
        {
            // Arrange
            string testIp = "192.168.0.1";
            var ip2cResult = new InformationDTO
            {
                CountryName = "United Kingdom",
                TwoLetterCode = "GB",
                ThreeLetterCode = "GBR"
            };

            var country = new Country
            {
                Id = 1,
                Name = "United Kingdom",
                TwoLetterCode = "GB",
                ThreeLetterCode = "GBR"
            };

            _ipAddressRepositoryMock.Setup(repo => repo.GetSingleIPAddress(testIp))
                .ReturnsAsync((IPAddress)null);

            _httpClientServiceMock.Setup(service => service.Execute(testIp))
                .ReturnsAsync(ip2cResult);

            _ipAddressRepositoryMock.Setup(repo => repo.GetCountry(ip2cResult))
                .ReturnsAsync(country);

            // Act
            var result = await _ipInformationService.GetIpDetailsAsync(testIp);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("United Kingdom", result.CountryName);
            _httpClientServiceMock.Verify(service => service.Execute(testIp), Times.Once);
            _ipAddressRepositoryMock.Verify(repo => repo.AddIpAddress(It.IsAny<IPAddress>()), Times.Once);
        }
    }

}
