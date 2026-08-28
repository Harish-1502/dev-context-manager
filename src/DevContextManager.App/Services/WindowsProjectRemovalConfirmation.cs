using System.Windows;

namespace DevContextManager.App.Services;

public sealed class WindowsProjectRemovalConfirmation
    : IProjectRemovalConfirmation
{
    public bool ConfirmRemoval(string projectName)
    {
        MessageBoxResult result = MessageBox.Show(
            $"Remove \"{projectName}\" from Dev Context Manager?\n\n" +
            "The project folder and its files will not be deleted.",
            "Remove project",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        return result == MessageBoxResult.Yes;
    }
}