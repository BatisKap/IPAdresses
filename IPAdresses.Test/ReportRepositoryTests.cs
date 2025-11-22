using IPAdresses.Application.Database;
using IPAdresses.Application.Models;
using IPAdresses.Application.Repository;
using Microsoft.EntityFrameworkCore;

public class ReportRepositoryTests
{
    private readonly ReportRepository _repository;
    private readonly AppDbContext _dbContext;

    public ReportRepositoryTests()
    {
        // SQLite In-Memory database for testing
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.OpenConnection(); 
        _dbContext.Database.EnsureCreated(); 

        _repository = new ReportRepository(_dbContext);

        SeedData();
    }

    private void SeedData()
    {
        var country1 = new Country
        {
            Id = 1,
            Name = "Country1",
            TwoLetterCode = "C1",
            ThreeLetterCode = "CO1",
            CreatedAt = DateTime.UtcNow
        };

        var country2 = new Country
        {
            Id = 2,
            Name = "Country2",
            TwoLetterCode = "C2",
            ThreeLetterCode = "CO2",
            CreatedAt = DateTime.UtcNow
        };

        var ip1 = new IPAddress
        {
            Id = 1,
            CountryId = country1.Id,
            IP = "123.45.67.89",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var ip2 = new IPAddress
        {
            Id = 2,
            CountryId = country2.Id,
            IP = "98.76.54.32",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Countries.AddRange(country1, country2);
        _dbContext.IPAddresses.AddRange(ip1, ip2);
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task GetCountryReportsAsync_ShouldReturnCorrectReport_ForAllCountries()
    {
        // Act
        var result = await _repository.GetCountryReportsAsync(null);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.CountryName == "Country1" && r.AddressesCount == 1);
        Assert.Contains(result, r => r.CountryName == "Country2" && r.AddressesCount == 1);
    }

    [Fact]
    public async Task GetCountryReportsAsync_ShouldReturnCorrectReport_ForSpecificCountries()
    {
        // Act
        var result = await _repository.GetCountryReportsAsync(new[] { "C1" });

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Country1", result.First().CountryName);
        Assert.Equal(1, result.First().AddressesCount);
    }
}
