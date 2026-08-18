using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

namespace DevContextManager.Application.Tests.Projects;

public sealed class ProjectCatalogServiceTests
{
    private static readonly DateTimeOffset UtcNow =
        new(2026, 8, 18, 22, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task AddCreatesProjectWithNormalizedPath()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            NormalizedPath = @"C:\Projects\Example"
        };

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.AddProjectAsync(
                "  Example project  ",
                @"C:\Projects\Example\");

        Project project = result.Value
            ?? throw new InvalidOperationException(
                "The successful result did not contain a project.");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        Assert.Null(result.ErrorMessage);
        Assert.Equal("Example project", project.Name);
        Assert.Equal(@"C:\Projects\Example", project.RootPath);
        Assert.Equal(UtcNow, project.CreatedAtUtc);
        Assert.Equal(UtcNow, project.UpdatedAtUtc);
        Assert.Same(project, repository.AddedProject);
        Assert.Equal(
            @"C:\Projects\Example\",
            directoryService.LastPathToNormalize);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddRejectsInvalidName(string? name)
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService();

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.AddProjectAsync(
                name!,
                @"C:\Projects\Example");

        AssertFailure(
            result,
            ProjectCatalogError.InvalidName);

        Assert.Null(directoryService.LastPathToNormalize);
        Assert.Null(repository.AddedProject);
    }

    [Fact]
    public async Task AddRejectsInvalidRootPath()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            CanNormalize = false
        };

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.AddProjectAsync(
                "Example",
                "relative-path");

        AssertFailure(
            result,
            ProjectCatalogError.InvalidRootPath);

        Assert.Null(repository.AddedProject);
    }

    [Fact]
    public async Task AddRejectsMissingDirectory()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            DirectoryExistsResult = false,
            NormalizedPath = @"C:\Projects\Missing"
        };

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.AddProjectAsync(
                "Missing",
                @"C:\Projects\Missing");

        AssertFailure(
            result,
            ProjectCatalogError.DirectoryNotFound);

        Assert.Equal(
            directoryService.NormalizedPath,
            directoryService.LastDirectoryExistsPath);
        Assert.Null(repository.AddedProject);
    }

    [Fact]
    public async Task AddRejectsDuplicateRootPath()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            NormalizedPath = @"C:\Projects\Example"
        };

        repository.Projects.Add(Project.Create(
            "Existing",
            directoryService.NormalizedPath,
            UtcNow));

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.AddProjectAsync(
                "Duplicate",
                @"c:\projects\example");

        AssertFailure(
            result,
            ProjectCatalogError.DuplicateRootPath);

        Assert.Single(repository.Projects);
        Assert.Null(repository.AddedProject);
    }

    [Fact]
    public async Task ListReturnsRepositoryProjects()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService();

        repository.Projects.Add(Project.Create(
            "Alpha",
            @"C:\Projects\Alpha",
            UtcNow));

        repository.Projects.Add(Project.Create(
            "Bravo",
            @"C:\Projects\Bravo",
            UtcNow));

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        IReadOnlyList<Project> projects =
            await service.ListProjectsAsync();

        Assert.Collection(
            projects,
            project => Assert.Equal("Alpha", project.Name),
            project => Assert.Equal("Bravo", project.Name));
    }

    [Fact]
    public async Task UpdateChangesProjectAndExcludesItsIdFromDuplicateCheck()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            NormalizedPath = @"C:\Projects\Updated"
        };

        Project existing = Project.Create(
            "Original",
            @"C:\Projects\Original",
            UtcNow.AddHours(-1));

        repository.Projects.Add(existing);

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.UpdateProjectAsync(
                existing.Id,
                "  Updated  ",
                @"C:\Projects\Updated\");

        Project updated = result.Value
            ?? throw new InvalidOperationException(
                "The successful result did not contain a project.");

        Assert.True(result.IsSuccess);
        Assert.Equal("Updated", updated.Name);
        Assert.Equal(
            directoryService.NormalizedPath,
            updated.RootPath);
        Assert.Equal(UtcNow, updated.UpdatedAtUtc);
        Assert.Same(updated, repository.UpdatedProject);
        Assert.Equal(
            existing.Id,
            repository.LastExcludedProjectId);
    }

    [Fact]
    public async Task UpdateRejectsUnknownProject()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService();

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.UpdateProjectAsync(
                Guid.NewGuid(),
                "Updated",
                @"C:\Projects\Updated");

        AssertFailure(
            result,
            ProjectCatalogError.ProjectNotFound);

        Assert.Null(directoryService.LastPathToNormalize);
        Assert.Null(repository.UpdatedProject);
    }

    [Fact]
    public async Task UpdateRejectsPathUsedByAnotherProject()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService
        {
            NormalizedPath = @"C:\Projects\Existing"
        };

        Project target = Project.Create(
            "Target",
            @"C:\Projects\Target",
            UtcNow.AddHours(-1));

        Project conflictingProject = Project.Create(
            "Existing",
            directoryService.NormalizedPath,
            UtcNow.AddHours(-1));

        repository.Projects.Add(target);
        repository.Projects.Add(conflictingProject);

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<Project> result =
            await service.UpdateProjectAsync(
                target.Id,
                "Updated target",
                directoryService.NormalizedPath);

        AssertFailure(
            result,
            ProjectCatalogError.DuplicateRootPath);

        Assert.Equal("Target", target.Name);
        Assert.Equal(@"C:\Projects\Target", target.RootPath);
        Assert.Null(repository.UpdatedProject);
        Assert.Equal(
            target.Id,
            repository.LastExcludedProjectId);
    }

    [Fact]
    public async Task RemoveDeletesExistingProject()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService();

        Project project = Project.Create(
            "Example",
            @"C:\Projects\Example",
            UtcNow);

        repository.Projects.Add(project);

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<bool> result =
            await service.RemoveProjectAsync(project.Id);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
        Assert.Empty(repository.Projects);
    }

    [Fact]
    public async Task RemoveRejectsUnknownProject()
    {
        var repository = new FakeProjectRepository();
        var directoryService = new FakeProjectDirectoryService();

        ProjectCatalogService service =
            CreateService(repository, directoryService);

        ProjectCatalogResult<bool> result =
            await service.RemoveProjectAsync(Guid.NewGuid());

        AssertFailure(
            result,
            ProjectCatalogError.ProjectNotFound);
    }

    private static ProjectCatalogService CreateService(
        FakeProjectRepository repository,
        FakeProjectDirectoryService directoryService)
    {
        return new ProjectCatalogService(
            repository,
            directoryService,
            new StubTimeProvider(UtcNow));
    }

    private static void AssertFailure<T>(
        ProjectCatalogResult<T> result,
        ProjectCatalogError expectedError)
    {
        Assert.False(result.IsSuccess);
        Assert.Equal(expectedError, result.Error);
        Assert.False(
            string.IsNullOrWhiteSpace(result.ErrorMessage));
    }

    private sealed class StubTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public StubTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _utcNow;
        }
    }

    private sealed class FakeProjectDirectoryService
        : IProjectDirectoryService
    {
        public bool CanNormalize { get; init; } = true;

        public string NormalizedPath { get; init; } =
            @"C:\Projects\Normalized";

        public bool DirectoryExistsResult { get; init; } = true;

        public string? LastPathToNormalize { get; private set; }

        public string? LastDirectoryExistsPath { get; private set; }

        public bool TryNormalizePath(
            string path,
            out string normalizedPath)
        {
            LastPathToNormalize = path;

            normalizedPath = CanNormalize
                ? NormalizedPath
                : string.Empty;

            return CanNormalize;
        }

        public bool DirectoryExists(string normalizedPath)
        {
            LastDirectoryExistsPath = normalizedPath;

            return DirectoryExistsResult;
        }
    }

    private sealed class FakeProjectRepository : IProjectRepository
    {
        public List<Project> Projects { get; } = [];

        public Project? AddedProject { get; private set; }

        public Project? UpdatedProject { get; private set; }

        public Guid? LastExcludedProjectId { get; private set; }

        public Task AddAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            AddedProject = project;
            Projects.Add(project);

            return Task.CompletedTask;
        }

        public Task<Project?> GetByIdAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Project? project = Projects.SingleOrDefault(
                candidate => candidate.Id == projectId);

            return Task.FromResult(project);
        }

        public Task<IReadOnlyList<Project>> ListAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            IReadOnlyList<Project> projects =
                Projects.ToList();

            return Task.FromResult(projects);
        }

        public Task UpdateAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            UpdatedProject = project;

            int projectIndex = Projects.FindIndex(
                candidate => candidate.Id == project.Id);

            if (projectIndex >= 0)
            {
                Projects[projectIndex] = project;
            }

            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int deletedCount = Projects.RemoveAll(
                project => project.Id == projectId);

            return Task.FromResult(deletedCount > 0);
        }

        public Task<bool> ExistsByRootPathAsync(
            string rootPath,
            Guid? excludedProjectId = null,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            LastExcludedProjectId = excludedProjectId;

            bool exists = Projects.Any(project =>
                project.Id != excludedProjectId
                && string.Equals(
                    project.RootPath,
                    rootPath,
                    StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(exists);
        }
    }
}
