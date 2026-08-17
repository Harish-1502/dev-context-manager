using System.Globalization;
using System.IO;
using System.Windows;

using DevContextManager.App.ViewModels;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Serilog;

namespace DevContextManager.App;

public partial class App : System.Windows.Application
{
    private readonly IHost _host;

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

        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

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

        builder.Services.AddSingleton<MainWindowViewModel>();
        builder.Services.AddSingleton<MainWindow>();

        _host = builder.Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        await _host.StartAsync();

        ILogger<App> logger =
            _host.Services.GetRequiredService<ILogger<App>>();

        LogApplicationStarted(logger);

        MainWindow mainWindow =
            _host.Services.GetRequiredService<MainWindow>();

        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        ILogger<App> logger =
            _host.Services.GetRequiredService<ILogger<App>>();

        LogApplicationStopping(logger);

        await _host.StopAsync();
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
        Message = "Dev Context Manager stopping")]
    private static partial void LogApplicationStopping(
        ILogger<App> logger);
}