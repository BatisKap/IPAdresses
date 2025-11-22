using IPAdresses.Application;
using IPAdresses.Application.Database;
using IPAdresses.Application.Repository;
using IPAdresses.Application.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Register AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ICache, MemoryCacheAdapter>();
//use Decorator pattern to add caching to the repository
builder.Services.AddScoped<IIPAddressRepository, IPAddressRepository>();
builder.Services.Decorate<IIPAddressRepository, IPCacheService>();

builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IIpInformationService, IpInformationService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Add HttpClientFactory for external service calls
builder.Services.AddHttpClient("Ip2cClient", config =>
{
    config.BaseAddress = new Uri("https://ip2c.org/");
    config.Timeout = new TimeSpan(0, 0, 30);
});
builder.Services.AddScoped<IHttpClientServiceImplementation, HttpClientFactoryService>();
builder.Services.AddHostedService<TimedIpUpdateBackgroundService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
