using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;

using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;

using Microsoft.Extensions.Logging;

namespace DevContextManager.App.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly ProjectCatalogService _projectCatalogService;
    private readonly ILogger<MainWindowViewModel> _logger;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "Ready.";

    public MainWindowViewModel(
        ProjectCatalogService projectCatalogService,
        ILogger<MainWindowViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(projectCatalogService);
        ArgumentNullException.ThrowIfNull(logger);

        _projectCatalogService = projectCatalogService;
        _logger = logger;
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

    [LoggerMessage(
        EventId = 200,
        Level = LogLevel.Error,
        Message = "Failed to load the project catalog")]
    private static partial void LogProjectsLoadFailed(
        ILogger<MainWindowViewModel> logger,
        Exception exception);
}
