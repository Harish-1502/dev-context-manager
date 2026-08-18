using DevContextManager.Domain.Projects;

namespace DevContextManager.Application.Projects;

public sealed class ProjectCatalogService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProjectDirectoryService _projectDirectoryService;
    private readonly TimeProvider _timeProvider;

    public ProjectCatalogService(
        IProjectRepository projectRepository,
        IProjectDirectoryService projectDirectoryService,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(projectRepository);
        ArgumentNullException.ThrowIfNull(projectDirectoryService);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _projectRepository = projectRepository;
        _projectDirectoryService = projectDirectoryService;
        _timeProvider = timeProvider;
    }

    public async Task<ProjectCatalogResult<Project>> AddProjectAsync(
        string name,
        string rootPath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Failure<Project>(
                ProjectCatalogError.InvalidName,
                "Project name is required.");
        }

        if (!_projectDirectoryService.TryNormalizePath(
            rootPath,
            out string normalizedRootPath))
        {
            return Failure<Project>(
                ProjectCatalogError.InvalidRootPath,
                "A valid absolute project directory is required.");
        }

        if (!_projectDirectoryService.DirectoryExists(
            normalizedRootPath))
        {
            return Failure<Project>(
                ProjectCatalogError.DirectoryNotFound,
                "The selected project directory does not exist.");
        }

        if (await _projectRepository.ExistsByRootPathAsync(
            normalizedRootPath,
            cancellationToken: cancellationToken))
        {
            return Failure<Project>(
                ProjectCatalogError.DuplicateRootPath,
                "This project directory is already registered.");
        }

        Project project = Project.Create(
            name,
            normalizedRootPath,
            _timeProvider.GetUtcNow());

        await _projectRepository.AddAsync(
            project,
            cancellationToken);

        return Success(project);
    }

    public Task<IReadOnlyList<Project>> ListProjectsAsync(
        CancellationToken cancellationToken = default)
    {
        return _projectRepository.ListAsync(cancellationToken);
    }

    public async Task<ProjectCatalogResult<Project>> UpdateProjectAsync(
        Guid projectId,
        string name,
        string rootPath,
        CancellationToken cancellationToken = default)
    {
        Project? project = await _projectRepository.GetByIdAsync(
            projectId,
            cancellationToken);

        if (project is null)
        {
            return Failure<Project>(
                ProjectCatalogError.ProjectNotFound,
                "The selected project was not found.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Failure<Project>(
                ProjectCatalogError.InvalidName,
                "Project name is required.");
        }

        if (!_projectDirectoryService.TryNormalizePath(
            rootPath,
            out string normalizedRootPath))
        {
            return Failure<Project>(
                ProjectCatalogError.InvalidRootPath,
                "A valid absolute project directory is required.");
        }

        if (!_projectDirectoryService.DirectoryExists(
            normalizedRootPath))
        {
            return Failure<Project>(
                ProjectCatalogError.DirectoryNotFound,
                "The selected project directory does not exist.");
        }

        if (await _projectRepository.ExistsByRootPathAsync(
            normalizedRootPath,
            projectId,
            cancellationToken))
        {
            return Failure<Project>(
                ProjectCatalogError.DuplicateRootPath,
                "This project directory is already registered.");
        }

        project.UpdateDetails(
            name,
            normalizedRootPath,
            _timeProvider.GetUtcNow());

        await _projectRepository.UpdateAsync(
            project,
            cancellationToken);

        return Success(project);
    }

    public async Task<ProjectCatalogResult<bool>> RemoveProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        bool removed = await _projectRepository.DeleteAsync(
            projectId,
            cancellationToken);

        if (!removed)
        {
            return Failure<bool>(
                ProjectCatalogError.ProjectNotFound,
                "The selected project was not found.");
        }

        return Success(true);
    }

    private static ProjectCatalogResult<T> Success<T>(T value)
    {
        return new ProjectCatalogResult<T>(
            isSuccess: true,
            value,
            error: null,
            errorMessage: null);
    }

    private static ProjectCatalogResult<T> Failure<T>(
        ProjectCatalogError error,
        string errorMessage)
    {
        return new ProjectCatalogResult<T>(
            isSuccess: false,
            value: default,
            error,
            errorMessage);
    }
}
