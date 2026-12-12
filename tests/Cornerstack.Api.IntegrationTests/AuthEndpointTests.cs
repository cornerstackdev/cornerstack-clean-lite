using System.Net;
using System.Net.Http.Json;

namespace Cornerstack.Api.IntegrationTests;

public class AuthEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Register_rejects_weak_password_and_bad_email()
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync("/api/auth/register", new { email = "a@example.com", password = "short" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.PostAsJsonAsync("/api/auth/register", new { email = "nope", password = "long-enough-pw" })).StatusCode);
    }

    [Fact]
    public async Task Register_twice_with_same_email_conflicts_case_insensitively()
    {
        var client = factory.CreateClient();
        await client.RegisterAsync("dup@example.com");
        var again = await client.PostAsJsonAsync("/api/auth/register", new { email = "DUP@example.com", password = "S3cure-passw0rd!" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Login_succeeds_with_correct_password_and_fails_with_wrong_one()
    {
        var client = factory.CreateClient();
        await client.RegisterAsync("login@example.com");

        var ok = await client.PostAsJsonAsync("/api/auth/login", new { email = "login@example.com", password = "S3cure-passw0rd!" });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);

        var wrong = await client.PostAsJsonAsync("/api/auth/login", new { email = "login@example.com", password = "wrong-password" });
        var unknown = await client.PostAsJsonAsync("/api/auth/login", new { email = "nobody@example.com", password = "wrong-password" });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        // Same detail message for both: the API must not reveal which accounts exist.
        var wrongDetail = (await wrong.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("detail").GetString();
        var unknownDetail = (await unknown.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("detail").GetString();
        Assert.Equal(wrongDetail, unknownDetail);
    }
}
