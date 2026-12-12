using Cornerstack.Domain.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cornerstack.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> b)
    {
        b.ToTable("projects");
        b.HasKey(p => p.Id);
        b.Property(p => p.Id).ValueGeneratedNever();
        b.Property(p => p.OwnerId).IsRequired();
        b.HasIndex(p => p.OwnerId);
        // Deleting a user removes their projects.
        b.HasOne<Cornerstack.Domain.Users.User>().WithMany().HasForeignKey(p => p.OwnerId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        b.Property(p => p.Name).HasMaxLength(200).IsRequired();
        b.Property(p => p.CreatedAtUtc).IsRequired();
        b.HasIndex(p => p.CreatedAtUtc);

        // Deleting a project removes its tasks (tasks have no meaning without it).
        b.HasMany(p => p.Tasks).WithOne().HasForeignKey("ProjectId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        b.Navigation(p => p.Tasks).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
{
    public void Configure(EntityTypeBuilder<ProjectTask> b)
    {
        b.ToTable("project_tasks");
        b.HasKey(t => t.Id);
        b.Property(t => t.Id).ValueGeneratedNever();
        b.Property(t => t.Title).HasMaxLength(300).IsRequired();
        b.Property(t => t.IsDone).IsRequired();
    }
}
