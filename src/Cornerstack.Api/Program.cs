using Cornerstack.Application;
using Cornerstack.Application.Abstractions;
using Cornerstack.Application.Projects;
using Cornerstack.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddApplication().AddInfrastructure();

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

var projects = app.MapGroup("/api/projects");
projects.MapGet("/", async (IHandler<ListProjectsQuery, IReadOnlyList<ProjectDto>> h, CancellationToken ct) =>
    Results.Ok(await h.HandleAsync(new ListProjectsQuery(), ct)));
projects.MapPost("/", async (CreateProjectCommand cmd, IHandler<CreateProjectCommand, ProjectDto> h, CancellationToken ct) =>
{
    var dto = await h.HandleAsync(cmd, ct);
    return Results.Created($"/api/projects/{dto.Id}", dto);
});

app.Run();

public partial class Program;
