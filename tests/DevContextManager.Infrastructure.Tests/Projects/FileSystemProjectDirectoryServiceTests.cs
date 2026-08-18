using DevContextManager.Infrastructure.Projects;

namespace DevContextManager.Infrastructure.Tests.Projects;

public sealed class FileSystemProjectDirectoryServiceTests
{
    [Fact]
    public void TryNormalizePathReturnsCanonicalAbsolutePath()
    {
        var service =
            new FileSystemProjectDirectoryService();

        string basePath = Path.Combine(
            Path.GetTempPath(),
            "DevContextManager.PathTests",
            Guid.NewGuid().ToString("N"));

        string unnormalizedPath =
            $"  {Path.Combine(basePath, "child", "..")}" +
            $"{Path.DirectorySeparatorChar}  ";

        bool succeeded = service.TryNormalizePath(
            unnormalizedPath,
            out string normalizedPath);

        string expectedPath =
            Path.TrimEndingDirectorySeparator(
                Path.GetFullPath(basePath));

        Assert.True(succeeded);
        Assert.Equal(expectedPath, normalizedPath);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("relative-path")]
    public void TryNormalizePathRejectsNonAbsoluteInput(
        string? path)
    {
        var service =
            new FileSystemProjectDirectoryService();

        bool succeeded = service.TryNormalizePath(
            path!,
            out string normalizedPath);

        Assert.False(succeeded);
        Assert.Equal(string.Empty, normalizedPath);
    }

    [Fact]
    public void DirectoryExistsReportsRealFilesystemState()
    {
        var service =
            new FileSystemProjectDirectoryService();

        string temporaryDirectory = Path.Combine(
            Path.GetTempPath(),
            "DevContextManager.PathTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(temporaryDirectory);

        try
        {
            Assert.True(
                service.DirectoryExists(temporaryDirectory));

            Assert.False(
                service.DirectoryExists(
                    Path.Combine(
                        temporaryDirectory,
                        "missing")));
        }
        finally
        {
            Directory.Delete(
                temporaryDirectory,
                recursive: true);
        }
    }
}
