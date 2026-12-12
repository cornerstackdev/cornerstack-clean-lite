using Cornerstack.Application.Abstractions;

namespace Cornerstack.Application.Projects;

public sealed record ListProjectsQuery;

public sealed class ListProjectsHandler(IProjectRepository repository, IUserContext user)
    : IHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async Task<IReadOnlyList<ProjectDto>> HandleAsync(ListProjectsQuery request, CancellationToken ct = default)
    {
        var projects = await repository.ListSummariesAsync(user.UserId, ct);
        return projects.Select(p => new ProjectDto(p.Id, p.Name, p.TaskCount)).ToList();
    }
}
