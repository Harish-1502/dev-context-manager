using Microsoft.Win32;

namespace DevContextManager.App.Services;

public sealed class WindowsProjectFolderPicker
    : IProjectFolderPicker
{
    public string? SelectFolder()
    {
        OpenFolderDialog dialog = new()
        {
            Title = "Select a project folder",
            Multiselect = false
        };

        bool? result = dialog.ShowDialog();

        if (result != true)
        {
            return null;
        }

        return dialog.FolderName;
    }
}
