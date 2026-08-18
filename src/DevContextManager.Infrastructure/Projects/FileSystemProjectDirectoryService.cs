using System.Security;
using DevContextManager.Application.Projects;

namespace DevContextManager.Infrastructure.Projects;

public sealed class FileSystemProjectDirectoryService
    : IProjectDirectoryService
{
    public bool TryNormalizePath(
        string path,
        out string normalizedPath)
    {
        normalizedPath = string.Empty;

        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        string trimmedPath = path.Trim();

        if (!Path.IsPathFullyQualified(trimmedPath))
        {
            return false;
        }

        try
        {
            string fullPath =
                Path.GetFullPath(trimmedPath);

            normalizedPath =
                Path.TrimEndingDirectorySeparator(fullPath);

            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
        catch (PathTooLongException)
        {
            return false;
        }
        catch (SecurityException)
        {
            return false;
        }
    }

    public bool DirectoryExists(string normalizedPath)
    {
        return Directory.Exists(normalizedPath);
    }
}
