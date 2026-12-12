using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Cornerstack.Api.IntegrationTests;

public class ProjectsEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Post_then_Get_returns_created_project()
    {
        var client = factory.CreateClient();
        var created = await client.PostAsJsonAsync("/api/projects", new { name = "Alpha" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var list = await client.GetFromJsonAsync<List<ProjectResponse>>("/api/projects");
        Assert.Contains(list!, p => p.Name == "Alpha");
    }

    private sealed record ProjectResponse(Guid Id, string Name, int TaskCount);
}
