using System.Globalization;
using System.IO;
using System.Windows;

using DevContextManager.App.ViewModels;
using DevContextManager.App.Services;
using DevContextManager.Application.Projects;
using DevContextManager.Infrastructure;
using DevContextManager.Infrastructure.Persistence;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;

namespace DevContextManager.App;

public partial class App : System.Windows.Application
{
    private readonly IHost _host;
    private bool _hostStarted;

    public App()
    {
        string logDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "DevContextManager",
            "logs");

        Directory.CreateDirectory(logDirectory);

        string logFilePath = Path.Combine(
            logDirectory,
            "dev-context-manager-.log");

        HostApplicationBuilder builder =
            Host.CreateApplicationBuilder();

        builder.Logging.ClearProviders();

        builder.Services.AddSerilog((_, loggerConfiguration) =>
            loggerConfiguration
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .WriteTo.File(
                    logFilePath,
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 14));

        builder.Services.AddDevContextInfrastructure();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ProjectCatalogService>();

        builder.Services.AddSingleton<MainWindowViewModel>();
        builder.Services.AddSingleton<IProjectFolderPicker,
            WindowsProjectFolderPicker>();
        builder.Services.AddSingleton<IProjectRemovalConfirmation,
            WindowsProjectRemovalConfirmation>();
        builder.Services.AddSingleton<MainWindow>();

        _host = builder.Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ILogger<App> logger =
            _host.Services.GetRequiredService<ILogger<App>>();

        try
        {
            await _host.StartAsync();
            _hostStarted = true;

            DatabaseInitializer databaseInitializer =
                _host.Services.GetRequiredService<
                    DatabaseInitializer>();

            await databaseInitializer.InitializeAsync();

            LogDatabaseInitialized(logger);
            LogApplicationStarted(logger);

            MainWindow mainWindow =
                _host.Services.GetRequiredService<MainWindow>();

            MainWindow = mainWindow;
            mainWindow.Show();
        }
        catch (Exception exception)
        {
            LogApplicationStartupFailed(
                logger,
                exception);

            MessageBox.Show(
                "Dev Context Manager could not initialize its " +
                "local data. Check the application logs for details.",
                "Dev Context Manager",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(-1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_hostStarted)
        {
            ILogger<App> logger =
                _host.Services.GetRequiredService<ILogger<App>>();

            LogApplicationStopping(logger);

            await _host.StopAsync();
        }

        _host.Dispose();

        base.OnExit(e);
    }

    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Information,
        Message = "Dev Context Manager started")]
    private static partial void LogApplicationStarted(
        ILogger<App> logger);

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Information,
        Message = "Local database initialized")]
    private static partial void LogDatabaseInitialized(
        ILogger<App> logger);

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Information,
        Message = "Dev Context Manager stopping")]
    private static partial void LogApplicationStopping(
        ILogger<App> logger);

    [LoggerMessage(
        EventId = 100,
        Level = LogLevel.Error,
        Message = "Dev Context Manager failed during startup")]
    private static partial void LogApplicationStartupFailed(
        ILogger<App> logger,
        Exception exception);
}
