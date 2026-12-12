using Cornerstack.Domain.Common;

namespace Cornerstack.Domain.Projects;

public sealed class Project : Entity
{
    private readonly List<ProjectTask> _tasks = [];

    private Project() { }

    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    public static Project Create(string name, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name is required.", nameof(name));
        return new Project { Name = name.Trim(), CreatedAtUtc = utcNow };
    }

    public ProjectTask AddTask(string title)
    {
        var task = ProjectTask.Create(title);
        _tasks.Add(task);
        return task;
    }
}
