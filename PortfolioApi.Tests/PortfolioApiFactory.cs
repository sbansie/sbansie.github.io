using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Data;

namespace PortfolioApi.Tests;

public class PortfolioApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"PortfolioTestDb-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Bestaande SQL Server DbContext registratie verwijderen
            var descriptors = services
                .Where(service =>
                    service.ServiceType ==
                        typeof(DbContextOptions<PortfolioDbContext>) ||
                    service.ServiceType ==
                        typeof(PortfolioDbContext) ||
                    service.ServiceType.Name.Contains(
                        "IDbContextOptionsConfiguration"))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            // Voor tests gebruiken we een aparte InMemory database
            services.AddDbContext<PortfolioDbContext>(
                options =>
                {
                    options.UseInMemoryDatabase(
                        _databaseName
                    );
                }
            );
        });
    }
}