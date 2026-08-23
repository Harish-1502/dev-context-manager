using DevContextManager.Application.Projects;

namespace DevContextManager.App.Tests.TestDoubles;

internal sealed class StubProjectDirectoryService
    : IProjectDirectoryService
{
    private readonly HashSet<string> _existingDirectories;

    public StubProjectDirectoryService(
        IEnumerable<string>? existingDirectories = null)
    {
        _existingDirectories = new HashSet<string>(
            existingDirectories ?? [],
            StringComparer.OrdinalIgnoreCase);
    }

    public bool TryNormalizePath(
        string path,
        out string normalizedPath)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            normalizedPath = string.Empty;
            return false;
        }

        normalizedPath = path.Trim();
        return true;
    }

    public bool DirectoryExists(string normalizedPath)
    {
        return _existingDirectories.Contains(normalizedPath);
    }
}
