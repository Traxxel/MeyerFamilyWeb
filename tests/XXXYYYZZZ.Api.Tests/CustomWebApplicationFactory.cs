using XXXYYYZZZ.Infrastructure.Auth;
using XXXYYYZZZ.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace XXXYYYZZZ.Api.Tests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<XXXYYYZZZDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<XXXYYYZZZDbContext>>();
            services.RemoveAll<XXXYYYZZZDbContext>();
            services.AddDbContext<XXXYYYZZZDbContext>(options =>
            {
                options.UseInMemoryDatabase("ApiTests");
            });

            using var scope = services.BuildServiceProvider().CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<XXXYYYZZZDbContext>();
            dbContext.Database.EnsureDeleted();
            dbContext.Database.EnsureCreated();

            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var adminRole = dbContext.Roles.Single(role => role.Name == "Admin");
            var user = dbContext.Users.Single(candidate => candidate.Email == "stefan@meyer-luenen.de");
            user.PasswordHash = passwordHasher.HashPassword("Test123!Aa");
            user.IsActive = true;

            var hasAdminRole = dbContext.UserRoles.Any(link => link.UserId == user.Id && link.RoleId == adminRole.Id);
            if (!hasAdminRole)
            {
                dbContext.UserRoles.Add(new Domain.Entities.UserRole
                {
                    UserId = user.Id,
                    RoleId = adminRole.Id
                });
            }

            dbContext.SaveChanges();
        });
    }
}
