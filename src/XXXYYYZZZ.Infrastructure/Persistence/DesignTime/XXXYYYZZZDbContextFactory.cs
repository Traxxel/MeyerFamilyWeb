using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace XXXYYYZZZ.Infrastructure.Persistence.DesignTime;

public sealed class XXXYYYZZZDbContextFactory : IDesignTimeDbContextFactory<XXXYYYZZZDbContext>
{
    public XXXYYYZZZDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "XXXYYYZZZ.Api"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        var optionsBuilder = new DbContextOptionsBuilder<XXXYYYZZZDbContext>();
        optionsBuilder.UseMySql(connectionString, ServerVersion.Parse("8.0.36-mysql"));

        return new XXXYYYZZZDbContext(optionsBuilder.Options);
    }
}
