using Cornerstack.Domain.Projects;

namespace Cornerstack.Application.Abstractions;

public interface IProjectRepository
{
    Task AddAsync(Project project, CancellationToken ct = default);
    Task<Project?> GetAsync(Guid id, CancellationToken ct = default);
    /// <summary>Read model for lists: counts tasks in the database instead of loading them.</summary>
    Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(CancellationToken ct = default);
}

public sealed record ProjectSummary(Guid Id, string Name, int TaskCount);
