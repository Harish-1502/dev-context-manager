using DevContextManager.Domain.Checkpoints;

namespace DevContextManager.Domain.Tests.Checkpoints;

public sealed class GitSnapshotTests
{
    // Test with a normal clean repository
    [Fact]
    public void CreateWithValidCleanRepositoryReturnsSnapshot()
    {
        var gitFileStates = Array.Empty<GitFileState>();

        GitSnapshot firstSnapshot = GitSnapshot.Create(
            "C:\\repos\\test",
            "main",
            "abc123",
            false,
            false,
            gitFileStates);

        Assert.Equal("C:\\repos\\test", firstSnapshot.RepositoryRoot);
        Assert.Equal("main", firstSnapshot.Branch);
        Assert.Equal("abc123", firstSnapshot.HeadCommit);
        Assert.False(firstSnapshot.IsDetachedHead);
        Assert.False(firstSnapshot.IsDirty);
        Assert.Empty(firstSnapshot.GitFileStates);

    }

    //Test with a detached head
    [Fact]
    public void CreateDetachedHeadReturnsSnapshot()
    {
        var gitFileStates = Array.Empty<GitFileState>();

        GitSnapshot firstSnapshot = GitSnapshot.Create(
            "C:\\repos\\test",
            null,
            "abc123",
            true,
            false,
            gitFileStates);

        Assert.Equal("C:\\repos\\test", firstSnapshot.RepositoryRoot);
        Assert.Null(firstSnapshot.Branch);
        Assert.Equal("abc123", firstSnapshot.HeadCommit);
        Assert.True(firstSnapshot.IsDetachedHead);
        Assert.False(firstSnapshot.IsDirty);
        Assert.Empty(firstSnapshot.GitFileStates);
    }

    // Test with a repository with a branch name but no commits
    [Fact]
    public void CreateWithUnbornRepositoryReturnsSnapshot()
    {
        var gitFileStates = Array.Empty<GitFileState>();

        GitSnapshot firstSnapshot = GitSnapshot.Create(
            "C:\\repos\\test",
            "main",
            null,
            false,
            false,
            gitFileStates);

        Assert.Equal("C:\\repos\\test", firstSnapshot.RepositoryRoot);
        Assert.Equal("main", firstSnapshot.Branch);
        Assert.Null(firstSnapshot.HeadCommit);
        Assert.False(firstSnapshot.IsDetachedHead);
        Assert.False(firstSnapshot.IsDirty);
        Assert.Empty(firstSnapshot.GitFileStates);
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void CreateWithInvalidRepositoryRootThrowsArgumentException(
        string repositoryRoot)
    {
        var gitFileStates = Array.Empty<GitFileState>();

        Assert.Throws<ArgumentException>(
            nameof(repositoryRoot),
            () => GitSnapshot.Create(
                repositoryRoot,
                "main",
                null,
                false,
                false,
                gitFileStates));
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void CreateWithInvalidBranchThrowsArgumentException(
        string branch)
    {
        var gitFileStates = Array.Empty<GitFileState>();

        Assert.Throws<ArgumentException>(
            nameof(branch),
            () => GitSnapshot.Create(
                "C:\\repos\\test",
                branch,
                null,
                false,
                false,
                gitFileStates));
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void CreateWithInvalidHeadCommitThrowsArgumentException(
        string headCommit)
    {
        var gitFileStates = Array.Empty<GitFileState>();

        Assert.Throws<ArgumentException>(
            nameof(headCommit),
            () => GitSnapshot.Create(
                "C:\\repos\\test",
                null,
                headCommit,
                true,
                false,
                gitFileStates));
    }

    [Fact]
    public void CreateWithDetachedHeadAndNoNullBranchThrowsArgumentException()
    {
        var gitFileStates = Array.Empty<GitFileState>();
        const string branch = "main";

        Assert.Throws<ArgumentException>(
            nameof(branch),
            () => GitSnapshot.Create(
                "C:\\repos\\test",
                branch,
                "abc123",
                true,
                false,
                gitFileStates));
    }

    [Fact]
    public void CreateWithNonDetachedHeadAndNullBranchThrowsArgumentException()
    {
        var gitFileStates = Array.Empty<GitFileState>();
        const string? branch = null;

        Assert.Throws<ArgumentException>(
            nameof(branch),
            () => GitSnapshot.Create(
            "C:\\repos\\test",
            branch,
            "abc123",
            false,
            false,
            gitFileStates));
    }

    [Fact]
    public void CreateWithDetachedHeadAndNullHeadCommitThrowsException()
    {
        var gitFileStates = Array.Empty<GitFileState>();
        const string? headCommit = null;

        Assert.Throws<ArgumentException>(
            nameof(headCommit),
            () => GitSnapshot.Create(
            "C:\\repos\\test",
            null,
            headCommit,
            true,
            false,
            gitFileStates));
    }

    [Fact]
    public void CreateWithNullGitFileStates()
    {
        GitFileState[]? gitFileStates = null;

        Assert.Throws<ArgumentNullException>(
            () => GitSnapshot.Create(
                "C:\\repos\\test",
                "main",
                "abc123",
                false,
                false,
                gitFileStates!));

    }

    [Fact]
    public void CreateWithOneNullInGitFileStates()
    {
        GitFileState fileState1 = GitFileState.Create(
            "src/NewName1.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName1.cs");

        GitFileState fileState2 = GitFileState.Create(
            "src/NewName2.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName2.cs");

        GitFileState[] gitFileStates =
            [
                fileState1,
                null!,
                fileState2
            ];

        Assert.Throws<ArgumentException>(
            nameof(gitFileStates), () =>
                GitSnapshot.Create(
                    "C:\\repos\\test",
                    "main",
                    "abc123",
                    false,
                    false,
                    gitFileStates!));

    }

    [Fact]
    public void CreateWithNonIsDirtyWithGitFileStatesThrowsException()
    {
        GitFileState fileState1 = GitFileState.Create(
            "src/NewName1.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName1.cs");

        GitFileState[] gitFileStates =
            [
                fileState1,
            ];

        bool isDirty = false;

        Assert.Throws<ArgumentException>(
            nameof(isDirty), () =>
                GitSnapshot.Create(
                    "C:\\repos\\test",
                    "main",
                    "abc123",
                    false,
                    isDirty,
                    gitFileStates!));

    }

    [Fact]
    public void CreateWithIsDirtyAndNoGitFileStatesThrowsException()
    {
        bool isDirty = true;

        GitFileState[] gitFileStates = [];

        Assert.Throws<ArgumentException>(
            nameof(isDirty), () =>
                GitSnapshot.Create(
                    "C:\\repos\\test",
                    "main",
                    "abc123",
                    false,
                    isDirty,
                    gitFileStates));
    }

    [Fact]
    public void CreateWithIsDirtyAndFileStatesExists()
    {
        GitFileState fileState1 = GitFileState.Create(
            "src/NewName1.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName1.cs");

        GitFileState[] gitFileStates =
            [
                fileState1,
            ];

        GitSnapshot firstSnapshot = GitSnapshot.Create(
            "C:\\repos\\test",
            "main",
            "abc123",
            false,
            true,
            gitFileStates);

        Assert.Equal("C:\\repos\\test", firstSnapshot.RepositoryRoot);
        Assert.Equal("main", firstSnapshot.Branch);
        Assert.Equal("abc123",firstSnapshot.HeadCommit);
        Assert.False(firstSnapshot.IsDetachedHead);
        Assert.True(firstSnapshot.IsDirty);
        Assert.Single(firstSnapshot.GitFileStates);
    }

    [Fact]
    public void CreateValidSnaphotAndChangeGitStateFilesAfterCreation()
    {
        GitFileState fileState1 = GitFileState.Create(
            "src/NewName1.cs",
            GitFileStatus.Renamed,
            GitFileStatus.Modified,
            "src/OldName1.cs");

        var gitFileStates = new List<GitFileState>
            {
                fileState1
            };

        GitSnapshot firstSnapshot = GitSnapshot.Create(
            "C:\\repos\\test",
            "main",
            "abc123",
            false,
            true,
            gitFileStates);

        gitFileStates.Clear();

        Assert.Equal("C:\\repos\\test", firstSnapshot.RepositoryRoot);
        Assert.Equal("main", firstSnapshot.Branch);
        Assert.Equal("abc123", firstSnapshot.HeadCommit);
        Assert.False(firstSnapshot.IsDetachedHead);
        Assert.True(firstSnapshot.IsDirty);
        Assert.Single(firstSnapshot.GitFileStates);
    }

    [Fact]
    public void CreateWithNullRepositoryRootReturnArgumentException()
    {
        const string? repositoryRoot = null;
        var gitStateFile = Array.Empty<GitFileState>();

        Assert.Throws<ArgumentException>(
            nameof(repositoryRoot), () =>
                GitSnapshot.Create(
                    repositoryRoot!,
                    "main",
                    "abc123",
                    false,
                    false,
                    gitStateFile));
    }
}
