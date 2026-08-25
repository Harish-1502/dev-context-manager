using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using DevContextManager.App.Services;
using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

using Microsoft.Extensions.Logging;

namespace DevContextManager.App.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly ProjectCatalogService _projectCatalogService;
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly IProjectFolderPicker _projectFolderPicker;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(BrowseForProjectFolderCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    private string _projectName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    private string _projectRootPath = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Ready.";

    public MainWindowViewModel(
        ProjectCatalogService projectCatalogService,
        ILogger<MainWindowViewModel> logger,
        IProjectFolderPicker projectFolderPicker)
    {
        ArgumentNullException.ThrowIfNull(projectCatalogService);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(projectFolderPicker);

        _projectCatalogService = projectCatalogService;
        _logger = logger;
        _projectFolderPicker = projectFolderPicker;
    }

    public string WindowTitle { get; } = "Dev Context Manager";

    public string Heading { get; } = "Projects";

    public ObservableCollection<ProjectListItemViewModel> Projects
    {
        get;
    } = [];

    public async Task LoadProjectsAsync(
        CancellationToken cancellationToken = default)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        StatusMessage = "Loading projects...";

        try
        {
            IReadOnlyList<Project> projects =
                await _projectCatalogService.ListProjectsAsync(
                    cancellationToken);

            Projects.Clear();

            foreach (Project project in projects)
            {
                Projects.Add(
                    ProjectListItemViewModel.FromProject(project));
            }

            StatusMessage = Projects.Count == 0
                ? "No projects have been added yet."
                : "Projects loaded.";
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            StatusMessage = "Project loading was canceled.";
        }
        catch (Exception exception)
        {
            LogProjectsLoadFailed(_logger, exception);

            StatusMessage =
                "Projects could not be loaded. Check the logs.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddProject))]
    private async Task AddProjectAsync()
    {
        IsBusy = true;
        StatusMessage = "Adding project...";

        try
        {
            ProjectCatalogResult<Project> result =
                await _projectCatalogService.AddProjectAsync(
                    ProjectName,
                    ProjectRootPath);

            if (!result.IsSuccess || result.Value is null)
            {
                StatusMessage = result.ErrorMessage ??
                    "The project could not be added.";

                return;
            }

            Projects.Add(
                ProjectListItemViewModel.FromProject(result.Value));

            ProjectName = string.Empty;
            ProjectRootPath = string.Empty;
            StatusMessage = "Project added.";
        }
        catch (Exception exception)
        {
            LogProjectAddFailed(_logger, exception);

            StatusMessage =
                "The project could not be added. Check the logs.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanAddProject()
    {
        return !IsBusy &&
            !string.IsNullOrWhiteSpace(ProjectName) &&
            !string.IsNullOrWhiteSpace(ProjectRootPath);
    }

    [RelayCommand(CanExecute = nameof(CanBrowseForProjectFolder))]
    private void BrowseForProjectFolder()
    {
        string? selectedFolder = _projectFolderPicker.SelectFolder();

        if (selectedFolder != null)
        {
            ProjectRootPath = selectedFolder;
        }
}

    private bool CanBrowseForProjectFolder()
    {
        return !IsBusy;
    }

    [LoggerMessage(
        EventId = 200,
        Level = LogLevel.Error,
        Message = "Failed to load the project catalog")]
    private static partial void LogProjectsLoadFailed(
        ILogger<MainWindowViewModel> logger,
        Exception exception);

    [LoggerMessage(
        EventId = 201,
        Level = LogLevel.Error,
        Message = "Failed to add a project")]
    private static partial void LogProjectAddFailed(
        ILogger<MainWindowViewModel> logger,
        Exception exception);
}
