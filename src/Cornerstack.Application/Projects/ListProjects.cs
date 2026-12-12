using Cornerstack.Application.Abstractions;

namespace Cornerstack.Application.Projects;

public sealed record ListProjectsQuery;

public sealed class ListProjectsHandler(IProjectRepository repository)
    : IHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async Task<IReadOnlyList<ProjectDto>> HandleAsync(ListProjectsQuery request, CancellationToken ct = default)
    {
        var projects = await repository.ListSummariesAsync(ct);
        return projects.Select(p => new ProjectDto(p.Id, p.Name, p.TaskCount)).ToList();
    }
}
