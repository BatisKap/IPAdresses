using IPAdresses.API.DTOs;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using IPAdresses.Application.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace IPAdresses.Test
{
    public class TimedIpUpdateBackgroundServiceTests
    {
        private readonly Mock<IServiceProvider> _serviceProviderMock;
        private readonly Mock<IServiceScope> _serviceScopeMock;
        private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;
        private readonly Mock<IHttpClientServiceImplementation> _httpClientServiceMock;
        private readonly Mock<IIPAddressRepository> _ipAddressRepositoryMock;

        private readonly TimedIpUpdateBackgroundService _backgroundService;

        private readonly List<LogEntry> _logEntries;

        public TimedIpUpdateBackgroundServiceTests()
        {
            _serviceProviderMock = new Mock<IServiceProvider>();
            _serviceScopeMock = new Mock<IServiceScope>();
            _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
            _httpClientServiceMock = new Mock<IHttpClientServiceImplementation>();
            _ipAddressRepositoryMock = new Mock<IIPAddressRepository>();

            _logEntries = new List<LogEntry>();
            var loggerMock = new Mock<ILogger<TimedIpUpdateBackgroundService>>();

            loggerMock.Setup(m => m.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()
            )).Callback<LogLevel, EventId, object, Exception, Delegate>((logLevel, eventId, state, exception, formatter) =>
            {
                _logEntries.Add(new LogEntry
                {
                    LogLevel = logLevel,
                    Message = state.ToString(),
                    Exception = exception
                });
            });

            _serviceScopeMock.Setup(x => x.ServiceProvider).Returns(_serviceProviderMock.Object);
            _serviceScopeFactoryMock.Setup(x => x.CreateScope()).Returns(_serviceScopeMock.Object);
            _serviceProviderMock.Setup(x => x.GetService(typeof(IServiceScopeFactory))).Returns(_serviceScopeFactoryMock.Object);
            _serviceProviderMock.Setup(x => x.GetService(typeof(IHttpClientServiceImplementation))).Returns(_httpClientServiceMock.Object);
            _serviceProviderMock.Setup(x => x.GetService(typeof(IIPAddressRepository))).Returns(_ipAddressRepositoryMock.Object);

            _backgroundService = new TimedIpUpdateBackgroundService(loggerMock.Object, _serviceProviderMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldHandleEmptyIpList()
        {
            // Arrange
            var stoppingToken = new CancellationTokenSource(TimeSpan.FromSeconds(2)).Token;
            var emptyIpList = new List<IPAddress>();
            var batchSize = 100;

            _ipAddressRepositoryMock.Setup(repo => repo.GetIpsInBatchAsync(It.IsAny<int>(), batchSize))
                .ReturnsAsync(emptyIpList);

            // Act
            await _backgroundService.StartAsync(stoppingToken);

            // Assert
            _ipAddressRepositoryMock.Verify(repo => repo.GetIpsInBatchAsync(It.IsAny<int>(), batchSize), Times.AtLeastOnce);
            _httpClientServiceMock.Verify(service => service.Execute(It.IsAny<string>()), Times.Never);
            _ipAddressRepositoryMock.Verify(repo => repo.UpdateIpInfoAsync(It.IsAny<IPAddress>(), It.IsAny<InformationDTO>()), 
                Times.Never);
        }

        [Fact]
        public async Task UpdateIpInformation_ShouldHandleExceptionsGracefully()
        {
            // Arrange
            var stoppingToken = new CancellationTokenSource(TimeSpan.FromSeconds(2)).Token;
            var ipList = new List<IPAddress>
            {
                new IPAddress { IP = "192.168.0.1" }
            };
            var batchSize = 100;

            _ipAddressRepositoryMock.Setup(repo => repo.GetIpsInBatchAsync(It.IsAny<int>(), batchSize))
                .ReturnsAsync(ipList);
            _httpClientServiceMock.Setup(service => service.Execute(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Test Exception"));

            // Act
            await _backgroundService.StartAsync(stoppingToken);

            // Assert
            var errorLog = _logEntries.FirstOrDefault(log => log.LogLevel == LogLevel.Error);
            Assert.NotNull(errorLog);
            Assert.Contains("An error occurred while updating IP information", errorLog.Message);
            Assert.IsType<Exception>(errorLog.Exception);
        }
        private class LogEntry
        {
            public LogLevel LogLevel { get; set; }
            public string Message { get; set; }
            public Exception Exception { get; set; }
        }
    }
}
