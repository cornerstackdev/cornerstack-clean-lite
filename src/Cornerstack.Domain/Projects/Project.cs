using Cornerstack.Domain.Common;

namespace Cornerstack.Domain.Projects;

public sealed class Project : Entity
{
    private readonly List<ProjectTask> _tasks = [];

    private Project() { }

    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    public static Project Create(Guid ownerId, string name, DateTime utcNow)
    {
        if (ownerId == Guid.Empty) throw new ArgumentException("Owner is required.", nameof(ownerId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name is required.", nameof(name));
        return new Project { OwnerId = ownerId, Name = name.Trim(), CreatedAtUtc = utcNow };
    }

    public ProjectTask AddTask(string title)
    {
        var task = ProjectTask.Create(title);
        _tasks.Add(task);
        return task;
    }
}
