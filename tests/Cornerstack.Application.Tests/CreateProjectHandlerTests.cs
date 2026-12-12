using Cornerstack.Application.Projects;
using Cornerstack.Infrastructure.Persistence;

namespace Cornerstack.Application.Tests;

public class CreateProjectHandlerTests
{
    [Fact]
    public async Task Handle_PersistsAndReturnsProject()
    {
        var repo = new InMemoryProjectRepository();
        var dto = await new CreateProjectHandler(repo, TimeProvider.System).HandleAsync(new("Alpha"));
        var list = await new ListProjectsHandler(repo).HandleAsync(new());
        Assert.Equal(dto.Id, Assert.Single(list).Id);
    }
}
