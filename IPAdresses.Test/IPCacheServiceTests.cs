using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using IPAdresses.Application.Services;
using Moq;
using System;

namespace IPAdresses.Test
{
    public class IPCacheServiceTests
    {
        private readonly Mock<ICache> _cacheMock;
        private readonly Mock<IIPAddressRepository> _decoratedMock;
        private readonly IPCacheService _cacheService;

        public IPCacheServiceTests()
        {
            _cacheMock = new Mock<ICache>();
            _decoratedMock = new Mock<IIPAddressRepository>();
            _cacheService = new IPCacheService(_cacheMock.Object, _decoratedMock.Object);
        }

        [Fact]
        public async Task AddIpAddress_ShouldCacheTheIPAddress()
        {
            // Arrange
            var ipAddress = new IPAddress { IP = "192.168.0.1" };
            _decoratedMock.Setup(repo => repo.AddIpAddress(ipAddress)).Returns(Task.CompletedTask);

            // Act
            await _cacheService.AddIpAddress(ipAddress);

            // Assert
            _decoratedMock.Verify(repo => repo.AddIpAddress(ipAddress), Times.Once);
            _cacheMock.Verify(cache => cache.Set(It.Is<string>(s => s == "ip_192.168.0.1"), ipAddress, TimeSpan.FromHours(1)), Times.Once);
        }

        [Fact]
        public async Task GetSingleIPAddress_ShouldReturnCachedIpAddress()
        {
            // Arrange
            var ip = "192.168.0.1";
            var cachedIpAddress = new IPAddress { IP = ip };
            _cacheMock.Setup(cache => cache.TryGetValue(It.IsAny<string>(), out cachedIpAddress)).Returns(true);

            // Act
            var result = await _cacheService.GetSingleIPAddress(ip);

            // Assert
            Assert.Equal(cachedIpAddress, result);
        }

        [Fact]
        public async Task GetSingleIPAddress_ShouldReturnFromDecoratedRepositoryWhenNotCached()
        {
            // Arrange
            var ip = "192.168.0.1";
            var ipAddressFromRepo = new IPAddress { IP = ip };
            _cacheMock.Setup(cache => cache.TryGetValue(It.IsAny<string>(), out It.Ref<IPAddress>.IsAny)).Returns(false);
            _decoratedMock.Setup(repo => repo.GetSingleIPAddress(ip)).ReturnsAsync(ipAddressFromRepo);
            _cacheMock.Setup(cache => cache.Set(It.IsAny<string>(), ipAddressFromRepo, TimeSpan.FromHours(1)));

            // Act
            var result = await _cacheService.GetSingleIPAddress(ip);

            // Assert
            Assert.Equal(ipAddressFromRepo, result);
        }

        [Fact]
        public async Task UpdateIpInfoAsync_ShouldRemoveCacheWhenUpdated()
        {
            // Arrange
            var ipAddress = new IPAddress { IP = "192.168.0.1" };
            var latestInfo = new InformationDTO();
            _decoratedMock.Setup(repo => repo.UpdateIpInfoAsync(ipAddress, latestInfo)).ReturnsAsync(true);
            _cacheMock.Setup(cache => cache.Remove(It.IsAny<string>()));

            // Act
            var result = await _cacheService.UpdateIpInfoAsync(ipAddress, latestInfo);

            // Assert
            Assert.True(result);
            _cacheMock.Verify(cache => cache.Remove(It.Is<string>(s => s == "ip_192.168.0.1")), Times.Once);
        }

        [Fact]
        public async Task UpdateIpInfoAsync_ShouldNotRemoveCacheWhenUpdateFails()
        {
            // Arrange
            var ipAddress = new IPAddress { IP = "192.168.0.1" };
            var latestInfo = new InformationDTO();
            _decoratedMock.Setup(repo => repo.UpdateIpInfoAsync(ipAddress, latestInfo)).ReturnsAsync(false);

            // Act
            var result = await _cacheService.UpdateIpInfoAsync(ipAddress, latestInfo);

            // Assert
            Assert.False(result);
            _cacheMock.Verify(cache => cache.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}