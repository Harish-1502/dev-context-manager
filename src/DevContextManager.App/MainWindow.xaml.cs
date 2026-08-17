using System.Windows;

using DevContextManager.App.ViewModels;

namespace DevContextManager.App;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}