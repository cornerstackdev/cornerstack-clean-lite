using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Cornerstack.Api.IntegrationTests;

/// <summary>Runs the API in memory with a throwaway signing key generated per run (nothing secret is committed).</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Jwt:SigningKey", Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        builder.UseSetting("ConnectionStrings:Default", "");
    }
}

public sealed record AuthResponse(string AccessToken, DateTime AccessTokenExpiresUtc);

public static class ClientExtensions
{
    public static async Task<AuthResponse> RegisterAsync(this HttpClient client, string email, string password = "S3cure-passw0rd!")
    {
        var res = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public static void Authorize(this HttpClient client, string accessToken) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
}
