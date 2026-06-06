using XXXYYYZZZ.Infrastructure.Auth;
using XXXYYYZZZ.Infrastructure.Configuration;
using XXXYYYZZZ.Infrastructure.Persistence;
using XXXYYYZZZ.Infrastructure.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace XXXYYYZZZ.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(options =>
        {
            options.DefaultConnection = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            options.ServerVersion = configuration["Database:ServerVersion"] ?? DatabaseOptions.DefaultServerVersion;
        });

        services.AddDbContext<XXXYYYZZZDbContext>((serviceProvider, options) =>
        {
            var databaseOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            options.UseMySql(
                databaseOptions.DefaultConnection,
                ServerVersion.Parse(databaseOptions.ServerVersion),
                mysqlOptions => mysqlOptions.MigrationsAssembly(typeof(XXXYYYZZZDbContext).Assembly.FullName));
        });

        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IPasswordPolicyValidator, PasswordPolicyValidator>();
        services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IProjectService, ProjectService>();

        return services;
    }
}
