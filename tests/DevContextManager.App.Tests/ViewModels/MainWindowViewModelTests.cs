using DevContextManager.App.Tests.TestDoubles;
using DevContextManager.App.ViewModels;
using DevContextManager.App.Services;
using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

using Microsoft.Extensions.Logging.Abstractions;

namespace DevContextManager.App.Tests.ViewModels;

public sealed class MainWindowViewModelTests
{

    private static MainWindowViewModel CreateViewModel(
        IProjectRepository repository,
        IProjectDirectoryService directoryService,
        IProjectFolderPicker folderPicker)
    {
        var projectCatalogService = new ProjectCatalogService(
            repository,
            directoryService,
            TimeProvider.System);

        var viewModel = new MainWindowViewModel(
            projectCatalogService,
            NullLogger<MainWindowViewModel>.Instance,
            folderPicker
            );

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

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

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

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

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

    [Fact]
    public void BrowseForProjectFolderCommandSetsSelectedPath()
    {
        const string selectedFolder = @"C:\Projects\Selected";

        var repository = new InMemoryProjectRepository();

        var directoryService = new StubProjectDirectoryService();

        var folderPicker = new StubProjectFolderPicker(selectedFolder);

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

        viewModel.BrowseForProjectFolderCommand.Execute(null);

        Assert.Equal(selectedFolder, viewModel.ProjectRootPath);
    }

    [Fact]
    public void BrowseForProjectFolderCommandPreservesPathWhenCancelled()
    {
        const string selectedFolder = @"C:\Projects\Existing";

        var repository = new InMemoryProjectRepository();

        var directoryService = new StubProjectDirectoryService();

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

        viewModel.ProjectRootPath = selectedFolder;

        viewModel.BrowseForProjectFolderCommand.Execute(null);

        Assert.Equal(selectedFolder, viewModel.ProjectRootPath);
    }

    [Fact]
    public async Task SelectingProjectPopulatesProjectFields()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 18, 18, 30, 0, TimeSpan.Zero);

        Project firstProject = Project.Create(
            "First project",
            @"C:\Projects\First",
            createdAt);

        var repository = new InMemoryProjectRepository([firstProject]);

        var directoryService = new StubProjectDirectoryService();

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

        await viewModel.LoadProjectsAsync();

        ProjectListItemViewModel visibleProject = Assert.Single(viewModel.Projects);

        viewModel.SelectedProject = visibleProject;

        Assert.False(viewModel.AddProjectCommand.CanExecute(null));
        Assert.Equal(firstProject.Name, viewModel.ProjectName);
        Assert.Equal(firstProject.RootPath, viewModel.ProjectRootPath);
    }

    [Fact]
    public async Task NewProjectCommandClearsSelectionAndInputs()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 18, 18, 30, 0, TimeSpan.Zero);

        Project firstProject = Project.Create(
            "First project",
            @"C:\Projects\First",
            createdAt);

        var repository = new InMemoryProjectRepository([firstProject]);

        var directoryService = new StubProjectDirectoryService();

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

        await viewModel.LoadProjectsAsync();

        ProjectListItemViewModel visibleProject = Assert.Single(viewModel.Projects);
        viewModel.SelectedProject = visibleProject;

        viewModel.NewProjectCommand.Execute(null);

        Assert.Null(viewModel.SelectedProject);
        Assert.Equal("",viewModel.ProjectName);
        Assert.Equal("",viewModel.ProjectRootPath);

        ProjectListItemViewModel remainingProject =
        Assert.Single(viewModel.Projects);

        Assert.Equal(firstProject.Id, remainingProject.Id);
    }

    [Fact]
    public async Task UpdateProjectCommandUpdatesExistingProject()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 18, 18, 30, 0, TimeSpan.Zero);

        Project firstProject = Project.Create(
            "First project",
            @"C:\Projects\First",
            createdAt);

        string updatedRootPath = @"C:\Projects\Updated_Root_path";

        var repository = new InMemoryProjectRepository([firstProject]);

        var directoryService = new StubProjectDirectoryService([updatedRootPath]);

        var folderPicker = new StubProjectFolderPicker();

        var viewModel = CreateViewModel(repository, directoryService, folderPicker);

        await viewModel.LoadProjectsAsync();

        ProjectListItemViewModel visibleProject = Assert.Single(viewModel.Projects);
        viewModel.SelectedProject = visibleProject;

        viewModel.ProjectName = "Updated Project Name";
        viewModel.ProjectRootPath = updatedRootPath;

        await viewModel.UpdateProjectCommand.ExecuteAsync(null);
        var projects = await repository.ListAsync(CancellationToken.None);

        var savedProject = Assert.Single(projects);
        var updatedVisibleProject = Assert.Single(viewModel.Projects);
        Assert.Equal(firstProject.Id, savedProject.Id);
        Assert.Equal("Updated Project Name", savedProject.Name);
        Assert.Equal(@"C:\Projects\Updated_Root_path", savedProject.RootPath);
        Assert.Equal(firstProject.Id, updatedVisibleProject.Id);
        Assert.Equal("Updated Project Name", updatedVisibleProject.Name);
        Assert.Equal(@"C:\Projects\Updated_Root_path", updatedVisibleProject.RootPath);
        Assert.Equal("Project updated.", viewModel.StatusMessage);
        Assert.Same(updatedVisibleProject, viewModel.SelectedProject);
        Assert.False(viewModel.IsBusy);

    }
}
