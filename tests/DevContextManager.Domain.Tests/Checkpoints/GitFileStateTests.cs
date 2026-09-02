using DevContextManager.Domain.Checkpoints;

namespace DevContextManager.Domain.Tests.Checkpoints;

public sealed class GitFileStateTests
{
    [Fact]
    public void CreateStoresFileState()
    {
        GitFileState fileState = GitFileState.Create(
            "src/NewName.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName.cs");

        Assert.Equal("src/NewName.cs", fileState.RelativePath);
        Assert.Equal(
            GitFileStatus.Renamed,
            fileState.IndexStatus);
        Assert.Equal(
            GitFileStatus.Modified,
            fileState.WorkingTreeStatus);
        Assert.Equal(
            "src/OldName.cs",
            fileState.OriginalPath);
        Assert.False(fileState.IsConflicted);
    }

    [Fact]
    public void CreatePreservesPathWhitespace()
    {
        const string relativePath =
            " folder/file with spaces.cs ";

        GitFileState fileState = GitFileState.Create(
            relativePath,
            GitFileStatus.Unmodified,
            GitFileStatus.Untracked);

        Assert.Equal(relativePath, fileState.RelativePath);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateRejectsInvalidRelativePath(
        string? relativePath)
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                relativePath!,
                GitFileStatus.Modified,
                GitFileStatus.Unmodified));
    }

    [Fact]
    public void CreateRejectsUnsupportedIndexStatus()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GitFileState.Create(
                "file.cs",
                (GitFileStatus)999,
                GitFileStatus.Unmodified));
    }

    [Fact]
    public void CreateRejectsUnsupportedWorkingTreeStatus()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GitFileState.Create(
                "file.cs",
                GitFileStatus.Unmodified,
                (GitFileStatus)999));
    }

    [Fact]
    public void CreateRejectsUnchangedNonConflictedFile()
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "file.cs",
                GitFileStatus.Unmodified,
                GitFileStatus.Unmodified));
    }

    [Theory]
    [InlineData(GitFileStatus.Renamed)]
    [InlineData(GitFileStatus.Copied)]
    public void CreateRequiresOriginalPathForRenameOrCopy(
        GitFileStatus status)
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "new-name.cs",
                status,
                GitFileStatus.Unmodified));
    }

    [Fact]
    public void WorkingTreeRenameRequiresAnOriginalPath()
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "new.cs",
                GitFileStatus.Unmodified,
                GitFileStatus.Renamed,
                null));
    }

    [Fact]
    public void CreateRejectsOriginalPathForOrdinaryChange()
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "file.cs",
                GitFileStatus.Modified,
                GitFileStatus.Unmodified,
                "old-file.cs"));
    }

    [Fact]
    public void CreateRequiresConflictFlagForUnmergedStatus()
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "file.cs",
                GitFileStatus.Unmerged,
                GitFileStatus.Modified));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateRenamedFileWithInvalidOriginalPathThrowsArgumentException(
        string? originalPath)
    {
        Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "new.cs",
                GitFileStatus.Renamed,
                GitFileStatus.Unmodified,
                originalPath));
    }

    [Fact]
    public void CreateStoresConflictedState()
    {
        GitFileState fileState = GitFileState.Create(
            "file.cs",
            GitFileStatus.Added,
            GitFileStatus.Added,
            isConflicted: true);

        Assert.True(fileState.IsConflicted);
    }

    [Fact]
    public void CreateReportsOriginalPathParameterName()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            GitFileState.Create(
                "new.cs",
                GitFileStatus.Renamed,
                GitFileStatus.Unmodified,
                null));

        Assert.Equal("originalPath", exception.ParamName);
    }
}