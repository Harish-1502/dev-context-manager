using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

namespace DevContextManager.App.Tests.TestDoubles;

internal sealed class InMemoryProjectRepository
    : IProjectRepository
{
    private readonly List<Project> _projects;

    public InMemoryProjectRepository(
        IEnumerable<Project>? projects = null)
    {
        _projects = projects?.ToList() ?? [];
    }

    public Task AddAsync(
        Project project,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        cancellationToken.ThrowIfCancellationRequested();

        _projects.Add(project);

        return Task.CompletedTask;
    }

    public Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Project? project = _projects.SingleOrDefault(
            candidate => candidate.Id == projectId);

        return Task.FromResult(project);
    }

    public Task<IReadOnlyList<Project>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Project> projects = _projects.ToArray();

        return Task.FromResult(projects);
    }

    public Task UpdateAsync(
        Project project,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        cancellationToken.ThrowIfCancellationRequested();

        int projectIndex = _projects.FindIndex(
            candidate => candidate.Id == project.Id);

        if (projectIndex < 0)
        {
            throw new InvalidOperationException(
                "The project does not exist.");
        }

        _projects[projectIndex] = project;

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        int removedCount = _projects.RemoveAll(
            project => project.Id == projectId);

        return Task.FromResult(removedCount > 0);
    }

    public Task<bool> ExistsByRootPathAsync(
        string rootPath,
        Guid? excludedProjectId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);
        cancellationToken.ThrowIfCancellationRequested();

        bool exists = _projects.Any(project =>
            project.Id != excludedProjectId &&
            string.Equals(
                project.RootPath,
                rootPath,
                StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(exists);
    }
}
