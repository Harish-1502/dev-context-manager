using DevContextManager.App.Tests.TestDoubles;
using DevContextManager.App.ViewModels;
using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

using Microsoft.Extensions.Logging.Abstractions;

namespace DevContextManager.App.Tests.ViewModels;

public sealed class MainWindowViewModelTests
{

    private static MainWindowViewModel CreateViewModel(
        IProjectRepository repository,
        IProjectDirectoryService directoryService)
    {
        var projectCatalogService = new ProjectCatalogService(
            repository,
            directoryService,
            TimeProvider.System);

        var viewModel = new MainWindowViewModel(
            projectCatalogService,
            NullLogger<MainWindowViewModel>.Instance);

        return viewModel;
    }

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

        var repository = new InMemoryProjectRepository(
            [firstProject, secondProject]);

        var directoryService = new StubProjectDirectoryService();

        var viewModel = CreateViewModel(repository, directoryService);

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

    [Fact]
    public async Task AddProjectCommandAddsProjectAndClearsInputs()
    {
        const string rootPath = @"C:\Projects\New";
        const string enteredRootPath = @"   C:\Projects\New   ";

        var repository = new InMemoryProjectRepository();

        var directoryService = new StubProjectDirectoryService([rootPath]);

        var viewModel = CreateViewModel(repository, directoryService);

        Assert.False(viewModel.AddProjectCommand.CanExecute(null));

        viewModel.ProjectName = "    New Project    ";
        viewModel.ProjectRootPath = enteredRootPath;

        Assert.True(viewModel.AddProjectCommand.CanExecute(null));

        await viewModel.AddProjectCommand.ExecuteAsync(null);

        var projects = await repository.ListAsync(CancellationToken.None);

        var addedProject = Assert.Single(projects);

        var visibleProject = Assert.Single(viewModel.Projects);

        Assert.Equal("New Project", addedProject.Name);
        Assert.Equal(rootPath, addedProject.RootPath);
        Assert.Equal("Project added.", viewModel.StatusMessage);
        Assert.Equal(addedProject.Id, visibleProject.Id);
        Assert.False(viewModel.IsBusy);

        Assert.Empty(viewModel.ProjectName);
        Assert.Empty(viewModel.ProjectRootPath);

        Assert.False(viewModel.AddProjectCommand.CanExecute(null));
    }
}
