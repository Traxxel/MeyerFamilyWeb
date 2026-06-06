using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Infrastructure.Auth;
using XXXYYYZZZ.Infrastructure.Persistence;
using XXXYYYZZZ.Shared.Auth;
using Microsoft.EntityFrameworkCore;

namespace XXXYYYZZZ.Infrastructure.Tests.Auth;

public sealed class LoginServiceTests
{
    [Fact]
    public async Task AuthenticateAsync_ReturnsSuccessForValidCredentials()
    {
        await using var dbContext = CreateDbContext();
        var passwordHasher = new Pbkdf2PasswordHasher();
        var adminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            Description = "Admin"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = "admin@example.com",
            Email = "admin@example.com",
            DisplayName = "Admin",
            PasswordHash = passwordHasher.HashPassword("StrongTest123!"),
            IsActive = true
        };

        dbContext.Roles.Add(adminRole);
        dbContext.Users.Add(user);
        dbContext.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = adminRole.Id,
            Role = adminRole,
            User = user
        });
        await dbContext.SaveChangesAsync();

        var service = new LoginService(dbContext, passwordHasher);

        var result = await service.AuthenticateAsync(new LoginRequest
        {
            UserNameOrEmail = "admin@example.com",
            Password = "StrongTest123!"
        });

        Assert.True(result.Succeeded);
        Assert.NotNull(result.User);
        Assert.Contains("Admin", result.User!.Roles);
    }

    [Fact]
    public async Task AuthenticateAsync_RejectsInvalidCredentials()
    {
        await using var dbContext = CreateDbContext();
        var passwordHasher = new Pbkdf2PasswordHasher();
        dbContext.Users.Add(new User
        {
            UserName = "user@example.com",
            Email = "user@example.com",
            PasswordHash = passwordHasher.HashPassword("StrongTest123!"),
            IsActive = true
        });
        await dbContext.SaveChangesAsync();

        var service = new LoginService(dbContext, passwordHasher);

        var result = await service.AuthenticateAsync(new LoginRequest
        {
            UserNameOrEmail = "user@example.com",
            Password = "WrongPassword1!"
        });

        Assert.False(result.Succeeded);
        Assert.Equal("invalid_credentials", result.ErrorCode);
    }

    private static XXXYYYZZZDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<XXXYYYZZZDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new XXXYYYZZZDbContext(options);
    }
}
