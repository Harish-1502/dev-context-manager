using DevContextManager.App.Services;

namespace DevContextManager.App.Tests.TestDoubles;

public sealed class StubProjectFolderPicker
    : IProjectFolderPicker
{
    private readonly string? _selectedFolder;

    public StubProjectFolderPicker(
        string? selectedFolder = null)
    {
        _selectedFolder = selectedFolder;

    }

    public string? SelectFolder()
    {
        return _selectedFolder;
    }
}