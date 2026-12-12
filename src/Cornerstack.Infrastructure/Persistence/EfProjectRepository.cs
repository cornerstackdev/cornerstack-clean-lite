using Cornerstack.Application.Abstractions;
using Cornerstack.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace Cornerstack.Infrastructure.Persistence;

public sealed class EfProjectRepository(AppDbContext db) : IProjectRepository
{
    public async Task AddAsync(Project project, CancellationToken ct = default)
    {
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
    }

    public Task<Project?> GetAsync(Guid id, CancellationToken ct = default) =>
        db.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<ProjectSummary>> ListSummariesAsync(CancellationToken ct = default) =>
        await db.Projects.AsNoTracking()
            .OrderBy(p => p.CreatedAtUtc)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Tasks.Count))
            .ToListAsync(ct);
}
