using Cornerstack.Application.Abstractions;
using Cornerstack.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Cornerstack.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();
        return services;
    }
}
