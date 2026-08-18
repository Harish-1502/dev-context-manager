using DevContextManager.Domain.Projects;

namespace DevContextManager.App.ViewModels;

public sealed class ProjectListItemViewModel
{
    private ProjectListItemViewModel(Project project)
    {
        Id = project.Id;
        Name = project.Name;
        RootPath = project.RootPath;
        CreatedAtUtc = project.CreatedAtUtc;
        UpdatedAtUtc = project.UpdatedAtUtc;
    }

    public Guid Id { get; }

    public string Name { get; }

    public string RootPath { get; }

    public DateTimeOffset CreatedAtUtc { get; }

    public DateTimeOffset UpdatedAtUtc { get; }

    public static ProjectListItemViewModel FromProject(
        Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        return new ProjectListItemViewModel(project);
    }
}
