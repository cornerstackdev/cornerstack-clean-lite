using System.Text;
using Cornerstack.Api;
using Cornerstack.Application;
using Cornerstack.Application.Abstractions;
using Cornerstack.Application.Auth;
using Cornerstack.Application.Projects;
using Cornerstack.Infrastructure;
using Cornerstack.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, HttpUserContext>();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddApplication().AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
// Token validation reads the same validated JwtOptions the token service signs with.
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((o, jwt) =>
    {
        var j = jwt.Value;
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = j.Issuer,
            ValidateAudience = true, ValidAudience = j.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(j.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

var auth = app.MapGroup("/api/auth").WithTags("Auth");
auth.MapPost("/register", async (RegisterCommand cmd, IHandler<RegisterCommand, AuthResponse> h, CancellationToken ct) =>
    Results.Ok(await h.HandleAsync(cmd, ct)));
auth.MapPost("/login", async (LoginCommand cmd, IHandler<LoginCommand, AuthResponse> h, CancellationToken ct) =>
    Results.Ok(await h.HandleAsync(cmd, ct)));

var projects = app.MapGroup("/api/projects").WithTags("Projects").RequireAuthorization();
projects.MapGet("/", async (IHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>> h, CancellationToken ct) =>
    Results.Ok(await h.HandleAsync(new ListProjectsQuery(), ct)));
projects.MapPost("/", async (CreateProjectCommand cmd, IHandler<CreateProjectCommand, ProjectDto> h, CancellationToken ct) =>
{
    var dto = await h.HandleAsync(cmd, ct);
    return Results.Created($"/api/projects/{dto.Id}", dto);
});

app.Run();

public partial class Program;
