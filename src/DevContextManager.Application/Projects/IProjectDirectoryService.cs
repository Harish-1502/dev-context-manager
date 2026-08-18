namespace DevContextManager.Application.Projects;

public interface IProjectDirectoryService
{
    bool TryNormalizePath(
        string path,
        out string normalizedPath);

    bool DirectoryExists(string normalizedPath);
}
