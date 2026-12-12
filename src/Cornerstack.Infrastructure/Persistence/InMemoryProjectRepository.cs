using System.Collections.Concurrent;
using Cornerstack.Application.Abstractions;
using Cornerstack.Domain.Projects;

namespace Cornerstack.Infrastructure.Persistence;

/// <summary>Placeholder store for the skeleton. EF Core (PostgreSQL / SQL Server) replaces it next.</summary>
public sealed class InMemoryProjectRepository : IProjectRepository
{
    private readonly ConcurrentDictionary<Guid, Project> _store = new();

    public Task AddAsync(Project project, CancellationToken ct = default)
    {
        _store[project.Id] = project;
        return Task.CompletedTask;
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task<IReadOnlyList<Project>> ListAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Project>>(_store.Values.OrderBy(p => p.CreatedAtUtc).ToList());
}
