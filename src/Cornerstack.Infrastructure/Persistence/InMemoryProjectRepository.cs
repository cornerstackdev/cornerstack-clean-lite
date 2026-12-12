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

    public Task<Project?> GetAsync(Guid id, Guid ownerId, CancellationToken ct = default) =>
        Task.FromResult(_store.GetValueOrDefault(id) is { } p && p.OwnerId == ownerId ? p : null);

    public Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(Guid ownerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<ProjectSummary>>(_store.Values.Where(p => p.OwnerId == ownerId).OrderBy(p => p.CreatedAtUtc)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Tasks.Count)).ToList());
}
