using Cornerstack.Domain.Projects;

namespace Cornerstack.Domain.Tests;

public class ProjectTests
{
    [Fact]
    public void Create_TrimsName() =>
        Assert.Equal("Alpha", Project.Create("  Alpha ", DateTime.UtcNow).Name);

    [Fact]
    public void Create_RejectsBlankName() =>
        Assert.Throws<ArgumentException>(() => Project.Create(" ", DateTime.UtcNow));

    [Fact]
    public void AddTask_AddsToProject()
    {
        var p = Project.Create("Alpha", DateTime.UtcNow);
        p.AddTask("Write spec");
        Assert.Single(p.Tasks);
    }
}
