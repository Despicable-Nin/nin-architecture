using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using espasyo.API.Data;

namespace espasyo.API.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set environment variables BEFORE the app reads config
        builder.UseSetting("DatabaseProvider", "Test");

        builder.ConfigureServices(services =>
        {
            // Remove ALL existing DbContextOptions registrations
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>))
                .ToList();
            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            // Register SQLite in-memory database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlite("Data Source=:memory:");
            });
        });
    }

    public ApplicationDbContext CreateContext()
    {
        var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        // Ensure tables exist (no migrations in test mode)
        context.Database.EnsureCreated();
        return context;
    }
}
