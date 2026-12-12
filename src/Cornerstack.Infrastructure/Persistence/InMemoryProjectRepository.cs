using System.Collections.Concurrent;
using Cornerstack.Application.Abstractions;
using Cornerstack.Domain.Projects;

namespace Cornerstack.Infrastructure.Persistence;

/// <summary>Placeholder store for the skeleton. Used when no connection string is configured.</summary>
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

    public Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ProjectSummary>>(_store.Values.OrderBy(p => p.CreatedAtUtc)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Tasks.Count)).ToList());
}
