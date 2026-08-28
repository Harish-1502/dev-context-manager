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

    private readonly IProjectRemovalConfirmation _projectRemovalConfirmation;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(BrowseForProjectFolderCommand))]
    [NotifyCanExecuteChangedFor(nameof(NewProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveProjectCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateProjectCommand))]
    private string _projectName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateProjectCommand))]
    private string _projectRootPath = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Ready.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpdateProjectCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveProjectCommand))]
    private ProjectListItemViewModel? _selectedProject;

    public MainWindowViewModel(
        ProjectCatalogService projectCatalogService,
        ILogger<MainWindowViewModel> logger,
        IProjectFolderPicker projectFolderPicker,
        IProjectRemovalConfirmation projectRemovalConfirmation)
    {
        ArgumentNullException.ThrowIfNull(projectCatalogService);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(projectFolderPicker);
        ArgumentNullException.ThrowIfNull(projectRemovalConfirmation);

        _projectCatalogService = projectCatalogService;
        _logger = logger;
        _projectFolderPicker = projectFolderPicker;
        _projectRemovalConfirmation = projectRemovalConfirmation;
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
            !string.IsNullOrWhiteSpace(ProjectRootPath) &&
            SelectedProject is null;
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

    partial void OnSelectedProjectChanged(
        ProjectListItemViewModel? value)
    {
        if (value is null)
        {
            return;
        }

        ProjectName = value.Name;
        ProjectRootPath = value.RootPath;
    }

    [RelayCommand(CanExecute = nameof(CanStartNewProject))]
    private void NewProject()
    {
        SelectedProject = null;
        ProjectName = "";
        ProjectRootPath = "";
    }

    private bool CanStartNewProject()
    {
        return !IsBusy;
    }

    [RelayCommand(CanExecute = nameof(CanUpdateProject))]
    private async Task UpdateProjectAsync()
    {
        ProjectListItemViewModel? projectToUpdate = SelectedProject;

        if (IsBusy || projectToUpdate is null)
            return;

        IsBusy = true;
        StatusMessage = "Updating project...";

        try
        {
            ProjectCatalogResult<Project> result =
                await _projectCatalogService.UpdateProjectAsync(
                    projectToUpdate.Id,
                    ProjectName,
                    ProjectRootPath);

            if (!result.IsSuccess || result.Value is null)
            {
                StatusMessage = result.ErrorMessage ??
                    "The project could not be updated.";

                return;
            }

            var updatedItem = ProjectListItemViewModel.FromProject(result.Value);
            var selectedProjectIndex = Projects.IndexOf(projectToUpdate);

            if (selectedProjectIndex < 0)
            {
                StatusMessage =
                    "The project was updated, but the project list could not be refreshed.";

                return;
            }

            Projects[selectedProjectIndex] = updatedItem;
            SelectedProject = updatedItem;

            StatusMessage = "Project updated.";
        }
        catch (Exception exception)
        {
            LogProjectUpdateFailed(_logger, exception);

            StatusMessage =
                "The project could not be added. Check the logs.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanUpdateProject()
    {
        return !IsBusy &&
                SelectedProject is not null &&
                !string.IsNullOrWhiteSpace(ProjectName) &&
                !string.IsNullOrWhiteSpace(ProjectRootPath);
    }

    [RelayCommand(CanExecute = nameof(CanRemoveProject))]
    private async Task RemoveProjectAsync()
    {
        ProjectListItemViewModel? projectToRemove = SelectedProject;

        if (IsBusy || projectToRemove is null)
        {
            return;
        }

        IsBusy = true;


        try
        {
            if (!_projectRemovalConfirmation.ConfirmRemoval(
                    projectToRemove.Name))
            {
                return;
            }
            StatusMessage = "Removing project....";
            var result =
                await _projectCatalogService.RemoveProjectAsync(
                    projectToRemove.Id);

            if (!result.IsSuccess || result.Value == false)
            {
                StatusMessage = result.ErrorMessage ??
                    "The project could not be removed.";

                return;
            }

            Projects.Remove(projectToRemove);
            ProjectName = "";
            ProjectRootPath = "";
            SelectedProject = null;
            StatusMessage = "Project removed.";
        }
        catch (Exception exception)
        {
            LogProjectRemoveFailed(_logger, exception);

            StatusMessage =
                "The project could not be removed. Check the logs.";
        }
        finally { IsBusy = false; }
    }

    private bool CanRemoveProject()
    {
        return !IsBusy &&
                SelectedProject is not null;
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

    [LoggerMessage(
    EventId = 202,
    Level = LogLevel.Error,
    Message = "Failed to update project.")]
    private static partial void LogProjectUpdateFailed(
    ILogger logger,
    Exception exception);

    [LoggerMessage(
    EventId = 203,
    Level = LogLevel.Error,
    Message = "Failed to remove project.")]
    private static partial void LogProjectRemoveFailed(
    ILogger logger,
    Exception exception);
}
