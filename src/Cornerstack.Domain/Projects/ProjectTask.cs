using Cornerstack.Domain.Common;

namespace Cornerstack.Domain.Projects;

public sealed class ProjectTask : Entity
{
    private ProjectTask() { }

    public string Title { get; private set; } = string.Empty;
    public bool IsDone { get; private set; }

    internal static ProjectTask Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title is required.", nameof(title));
        return new ProjectTask { Title = title.Trim() };
    }

    public void Complete() => IsDone = true;
}
