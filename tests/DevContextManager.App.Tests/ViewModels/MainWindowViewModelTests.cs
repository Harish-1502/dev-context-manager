using DevContextManager.App.ViewModels;
using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

using Microsoft.Extensions.Logging.Abstractions;

namespace DevContextManager.App.Tests.ViewModels;

public sealed class MainWindowViewModelTests
{
    [Fact]
    public async Task LoadProjectsAsyncPopulatesProjectList()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 18, 18, 30, 0, TimeSpan.Zero);

        Project firstProject = Project.Create(
            "First project",
            @"C:\Projects\First",
            createdAt);

        Project secondProject = Project.Create(
            "Second project",
            @"C:\Projects\Second",
            createdAt.AddMinutes(5));

        var repository = new ListOnlyProjectRepository(
            [firstProject, secondProject]);

        var catalogService = new ProjectCatalogService(
            repository,
            new UnusedProjectDirectoryService(),
            TimeProvider.System);

        var viewModel = new MainWindowViewModel(
            catalogService,
            NullLogger<MainWindowViewModel>.Instance);

        await viewModel.LoadProjectsAsync();

        Assert.Collection(
            viewModel.Projects,
            first =>
            {
                Assert.Equal(firstProject.Id, first.Id);
                Assert.Equal("First project", first.Name);
                Assert.Equal(
                    @"C:\Projects\First",
                    first.RootPath);
                Assert.Equal(createdAt, first.CreatedAtUtc);
                Assert.Equal(createdAt, first.UpdatedAtUtc);
            },
            second =>
            {
                Assert.Equal(secondProject.Id, second.Id);
                Assert.Equal("Second project", second.Name);
                Assert.Equal(
                    @"C:\Projects\Second",
                    second.RootPath);
            });

        Assert.False(viewModel.IsBusy);
        Assert.Equal("Projects loaded.", viewModel.StatusMessage);
    }

    private sealed class ListOnlyProjectRepository
        : IProjectRepository
    {
        private readonly IReadOnlyList<Project> _projects;

        public ListOnlyProjectRepository(
            IReadOnlyList<Project> projects)
        {
            _projects = projects;
        }

        public Task<IReadOnlyList<Project>> ListAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(_projects);
        }

        public Task AddAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<Project?> GetByIdAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task UpdateAsync(
            Project project,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<bool> DeleteAsync(
            Guid projectId,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<bool> ExistsByRootPathAsync(
            string rootPath,
            Guid? excludedProjectId = null,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class UnusedProjectDirectoryService
        : IProjectDirectoryService
    {
        public bool TryNormalizePath(
            string path,
            out string normalizedPath)
        {
            throw new NotSupportedException();
        }

        public bool DirectoryExists(string normalizedPath)
        {
            throw new NotSupportedException();
        }
    }
}
