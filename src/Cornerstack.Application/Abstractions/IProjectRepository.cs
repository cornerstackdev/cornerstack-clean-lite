using Cornerstack.Domain.Projects;

namespace Cornerstack.Application.Abstractions;

public interface IProjectRepository
{
    Task AddAsync(Project project, CancellationToken ct = default);
    /// <summary>Returns the project only if <paramref name="ownerId"/> owns it, so callers cannot probe other users' ids.</summary>
    Task<Project?> GetAsync(Guid id, Guid ownerId, CancellationToken ct = default);
    /// <summary>Read model for lists: counts tasks in the database instead of loading them.</summary>
    Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(Guid ownerId, CancellationToken ct = default);
}

public sealed record ProjectSummary(Guid Id, string Name, int TaskCount);
