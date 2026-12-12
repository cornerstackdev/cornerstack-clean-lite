using Cornerstack.Application.Abstractions;
using Cornerstack.Infrastructure.Identity;
using Cornerstack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cornerstack.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Uses PostgreSQL when ConnectionStrings:Default is set (user-secrets, env var or vault; never commit it).
    /// Without it the in-memory store is used so build, tests and quick start work with no database.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Section))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IPasswordHasher, Identity.PasswordHasher>();
        services.AddSingleton<ITokenService, TokenService>();

        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();
            services.AddSingleton<IUserRepository, InMemoryUserRepository>();
            return services;
        }

        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<IProjectRepository, EfProjectRepository>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        return services;
    }
}
