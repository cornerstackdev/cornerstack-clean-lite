using Cornerstack.Domain.Projects;

namespace Cornerstack.Domain.Tests;

public class ProjectTests
{
    private static readonly Guid Owner = Guid.NewGuid();

    [Fact]
    public void Create_TrimsName() =>
        Assert.Equal("Alpha", Project.Create(Owner, "  Alpha ", DateTime.UtcNow).Name);

    [Fact]
    public void Create_RejectsBlankName() =>
        Assert.Throws<ArgumentException>(() => Project.Create(Owner, " ", DateTime.UtcNow));

    [Fact]
    public void Create_RejectsEmptyOwner() =>
        Assert.Throws<ArgumentException>(() => Project.Create(Guid.Empty, "Alpha", DateTime.UtcNow));

    [Fact]
    public void AddTask_AddsToProject()
    {
        var p = Project.Create(Owner, "Alpha", DateTime.UtcNow);
        p.AddTask("Write spec");
        Assert.Single(p.Tasks);
    }
}
