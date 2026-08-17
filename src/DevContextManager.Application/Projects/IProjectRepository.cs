using DevContextManager.Domain.Projects;

namespace DevContextManager.Application.Projects;

public interface IProjectRepository
{
    Task AddAsync(
        Project project,
        CancellationToken cancellationToken = default);

    Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> ListAsync(
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Project project,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByRootPathAsync(
        string rootPath,
        Guid? excludedProjectId = null,
        CancellationToken cancellationToken = default);
}
