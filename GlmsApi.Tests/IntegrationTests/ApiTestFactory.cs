using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GlmsApi.Data;

namespace GlmsApi.Tests.IntegrationTests
{
    // Spins up the full API in memory for testing - no real DB needed
    public class ApiTestFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real SQL Server context
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                // Swap in an in-memory DB - each factory gets its own fresh DB
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("GlmsTestDb_" + Guid.NewGuid()));
            });
        }
    }
}
