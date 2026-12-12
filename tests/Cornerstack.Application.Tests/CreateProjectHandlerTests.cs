using Cornerstack.Application.Abstractions;
using Cornerstack.Application.Projects;
using Cornerstack.Infrastructure.Persistence;

namespace Cornerstack.Application.Tests;

public class CreateProjectHandlerTests
{
    private sealed class FakeUser(Guid id) : IUserContext { public Guid UserId { get; } = id; }

    [Fact]
    public async Task Handle_PersistsAndReturnsProject()
    {
        var repo = new InMemoryProjectRepository();
        var user = new FakeUser(Guid.NewGuid());
        var dto = await new CreateProjectHandler(repo, user, TimeProvider.System).HandleAsync(new("Alpha"));
        var list = await new ListProjectsHandler(repo, user).HandleAsync(new());
        Assert.Equal(dto.Id, Assert.Single(list).Id);
    }

    [Fact]
    public async Task List_only_returns_the_callers_projects()
    {
        var repo = new InMemoryProjectRepository();
        var alice = new FakeUser(Guid.NewGuid());
        var bob = new FakeUser(Guid.NewGuid());
        await new CreateProjectHandler(repo, alice, TimeProvider.System).HandleAsync(new("Alice's"));

        Assert.Empty(await new ListProjectsHandler(repo, bob).HandleAsync(new()));
        Assert.Single(await new ListProjectsHandler(repo, alice).HandleAsync(new()));
    }

    [Fact]
    public async Task Get_returns_null_for_another_users_project()
    {
        var repo = new InMemoryProjectRepository();
        var alice = new FakeUser(Guid.NewGuid());
        var dto = await new CreateProjectHandler(repo, alice, TimeProvider.System).HandleAsync(new("Alice's"));

        Assert.NotNull(await repo.GetAsync(dto.Id, alice.UserId));
        Assert.Null(await repo.GetAsync(dto.Id, Guid.NewGuid()));
    }
}
