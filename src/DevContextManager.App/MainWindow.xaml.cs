using System.Windows;

using DevContextManager.App.ViewModels;

namespace DevContextManager.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();

        _viewModel = viewModel;
        DataContext = viewModel;

        Loaded += MainWindowLoaded;
    }

    private async void MainWindowLoaded(
        object sender,
        RoutedEventArgs e)
    {
        Loaded -= MainWindowLoaded;

        await _viewModel.LoadProjectsAsync();
    }
}
