using Cornerstack.Application.Abstractions;
using Cornerstack.Domain.Projects;

namespace Cornerstack.Application.Projects;

public sealed record CreateProjectCommand(string Name);
public sealed record ProjectDto(Guid Id, string Name, int TaskCount);

public sealed class CreateProjectHandler(IProjectRepository repository, IUserContext user, TimeProvider clock)
    : IHandler<CreateProjectCommand, ProjectDto>
{
    public async Task<ProjectDto> HandleAsync(CreateProjectCommand request, CancellationToken ct = default)
    {
        var project = Project.Create(user.UserId, request.Name, clock.GetUtcNow().UtcDateTime);
        await repository.AddAsync(project, ct);
        return new ProjectDto(project.Id, project.Name, project.Tasks.Count);
    }
}
