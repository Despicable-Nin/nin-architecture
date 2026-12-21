using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using espasyo.API.Data;

namespace espasyo.API.Tests;

public class TestWebApplicationFactory : IDisposable
{
    private readonly WebApplication _webHost;
    private readonly IServiceScopeFactory _scopeFactory;

    public TestWebApplicationFactory()
    {
        var builder = WebApplication.CreateBuilder();

        // Override database config before services are built
        builder.Configuration["DatabaseProvider"] = "Sqlite";
        builder.Configuration["ConnectionStrings:SqliteConnection"] = "Data Source=:memory:";

        // Remove existing DbContext registration if any
        var descriptor = builder.Services.SingleOrDefault(
            d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
        if (descriptor != null)
            builder.Services.Remove(descriptor);

        // Register in-memory database for testing
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseInMemoryDatabase("EspasyoTestDb");
        });

        _webHost = builder.Build();
        _scopeFactory = _webHost.Services.GetRequiredService<IServiceScopeFactory>();

        // Ensure database is created
        using var scope = _webHost.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.EnsureCreated();

        _webHost.Start();
    }

    public HttpClient CreateClient()
    {
        return new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5041/")
        };
    }

    public ApplicationDbContext CreateContext()
    {
        var scope = _scopeFactory.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    public void Dispose()
    {
        try
        {
            _webHost.StopAsync().Wait();
        }
        catch
        {
            // Ignore disposal errors
        }
        GC.SuppressFinalize(this);
    }
}
