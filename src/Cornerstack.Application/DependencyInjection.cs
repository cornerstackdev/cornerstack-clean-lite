using Cornerstack.Application.Abstractions;
using Cornerstack.Application.Auth;
using Cornerstack.Application.Projects;
using Microsoft.Extensions.DependencyInjection;

namespace Cornerstack.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IHandler<CreateProjectCommand, ProjectDto>, CreateProjectHandler>();
        services.AddScoped<IHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>>, ListProjectsHandler>();
        services.AddScoped<IHandler<RegisterCommand, AuthResponse>, RegisterHandler>();
        services.AddScoped<IHandler<LoginCommand, AuthResponse>, LoginHandler>();
        return services;
    }
}
