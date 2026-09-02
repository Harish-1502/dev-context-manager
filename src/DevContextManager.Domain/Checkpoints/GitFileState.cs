namespace DevContextManager.Domain.Checkpoints;

public sealed class GitFileState
{
    private GitFileState()
    {
    }

    private GitFileState(
        string relativePath,
        GitFileStatus indexStatus,
        GitFileStatus workingTreeStatus,
        string? originalPath,
        bool isConflicted)
    {
        RelativePath = relativePath;
        IndexStatus = indexStatus;
        WorkingTreeStatus = workingTreeStatus;
        OriginalPath = originalPath;
        IsConflicted = isConflicted;
    }

    public string RelativePath { get; private set; } = null!;

    public GitFileStatus IndexStatus { get; private set; }

    public GitFileStatus WorkingTreeStatus { get; private set; }

    public string? OriginalPath { get; private set; }

    public bool IsConflicted { get; private set; }

    public static GitFileState Create(
        string relativePath,
        GitFileStatus indexStatus,
        GitFileStatus workingTreeStatus,
        string? originalPath = null,
        bool isConflicted = false
        )
    {
        ValidateRequiredPath(relativePath, nameof(relativePath));

        if (!Enum.IsDefined(indexStatus))
        {
            throw new ArgumentOutOfRangeException(
                nameof(indexStatus),
                "The index status is not supported.");
        }

        if (!Enum.IsDefined(workingTreeStatus))
        {
            throw new ArgumentOutOfRangeException(
                nameof(workingTreeStatus),
                "The working-tree status is not supported.");
        }

        bool fileRenamedOrCopied =
            indexStatus is GitFileStatus.Renamed or GitFileStatus.Copied ||
            workingTreeStatus is GitFileStatus.Renamed or GitFileStatus.Copied;

        if (fileRenamedOrCopied)
        {
            ValidateRequiredPath(
                originalPath!,
                nameof(originalPath));
        }
        else if (originalPath is not null)
        {
            throw new ArgumentException(
                "An original path is only valid for a renamed or copied file.",
                nameof(originalPath));
        }

        bool hasUnmergedStatus =
            indexStatus == GitFileStatus.Unmerged ||
            workingTreeStatus == GitFileStatus.Unmerged;

        if (hasUnmergedStatus && !isConflicted)
        {
            throw new ArgumentException(
                "An unmerged file must be marked as conflicted.",
                nameof(isConflicted));
        }

        if (!isConflicted &&
            indexStatus == GitFileStatus.Unmodified &&
            workingTreeStatus == GitFileStatus.Unmodified)
        {
            throw new ArgumentException(
                "A Git file state must contain a change or conflict.");
        }

        return new GitFileState(
            relativePath,
            indexStatus,
            workingTreeStatus,
            originalPath,
            isConflicted);
    }

    private static void ValidateRequiredPath(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "The path cannot be empty or whitespace.",
                parameterName);
        }
    }
}
