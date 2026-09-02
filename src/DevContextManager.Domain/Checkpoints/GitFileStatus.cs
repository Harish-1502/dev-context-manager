namespace DevContextManager.Domain.Checkpoints;

public enum GitFileStatus
{
    Unmodified,
    Added,
    Modified,
    Deleted,
    Renamed,
    Copied,
    TypeChanged,
    Untracked,
    Unmerged
}
