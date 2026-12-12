using System.Net;
using System.Net.Http.Json;

namespace Cornerstack.Api.IntegrationTests;

public class ProjectsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Projects_require_authentication()
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/projects")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync("/api/projects", new { name = "Alpha" })).StatusCode);
    }

    [Fact]
    public async Task Garbage_token_is_rejected()
    {
        var client = factory.CreateClient();
        client.Authorize("not.a.token");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/projects")).StatusCode);
    }

    [Fact]
    public async Task Post_then_Get_returns_created_project()
    {
        var client = factory.CreateClient();
        var tokens = await client.RegisterAsync("projects@example.com");
        client.Authorize(tokens.AccessToken);

        var created = await client.PostAsJsonAsync("/api/projects", new { name = "Alpha" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var list = await client.GetFromJsonAsync<List<ProjectResponse>>("/api/projects");
        Assert.Contains(list!, p => p.Name == "Alpha");
    }

    [Fact]
    public async Task Users_cannot_see_each_others_projects()
    {
        var alice = factory.CreateClient();
        alice.Authorize((await alice.RegisterAsync("alice@example.com")).AccessToken);
        await alice.PostAsJsonAsync("/api/projects", new { name = "Alice private" });

        var bob = factory.CreateClient();
        bob.Authorize((await bob.RegisterAsync("bob@example.com")).AccessToken);
        var list = await bob.GetFromJsonAsync<List<ProjectResponse>>("/api/projects");
        Assert.DoesNotContain(list!, p => p.Name == "Alice private");
    }

    private sealed record ProjectResponse(Guid Id, string Name, int TaskCount);
}
