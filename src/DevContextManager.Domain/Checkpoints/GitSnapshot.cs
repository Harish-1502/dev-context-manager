namespace DevContextManager.Domain.Checkpoints;

public sealed class GitSnapshot
{
    private GitSnapshot()
    {
    }

    public IReadOnlyList<GitFileState> GitFileStates { get; private set; } = null!;

    public string RepositoryRoot { get; private set; } = null!;

    public string? Branch { get; private set; }

    public bool IsDetachedHead { get; private set; }

    public bool IsDirty { get; private set; }
    
    public string? HeadCommit { get; private set; }

    private GitSnapshot(
        string repositoryRoot,
        string? branch,
        string? headCommit,
        bool isDetachedHead,
        bool isDirty,
        IReadOnlyList<GitFileState> gitFileStates)
    {
        RepositoryRoot = repositoryRoot;
        Branch = branch;
        IsDirty = isDirty;
        HeadCommit = headCommit;
        IsDetachedHead = isDetachedHead;

        var array = gitFileStates.ToArray();
        GitFileStates = Array.AsReadOnly(array);
    }

    public static GitSnapshot Create(
        string repositoryRoot,
        string? branch,
        string? headCommit,
        bool isDetachedHead,
        bool isDirty,
        IReadOnlyList<GitFileState> gitFileStates)
    {
        ValidateRequiredValue(
            repositoryRoot,
            nameof(repositoryRoot));

        if (branch is not null)
        {
            ValidateRequiredValue(branch, nameof(branch));
        }

        if (headCommit is not null)
        {
            ValidateRequiredValue(headCommit, nameof(headCommit));
        }

        if (isDetachedHead && branch is not null)
        {
            throw new ArgumentException(
                "A detached HEAD cannot have a branch.",
                nameof(branch));

        } 
        else if (!isDetachedHead && branch is null) 
        {
            throw new ArgumentException(
                "A non-detached Git snapshot must have a branch.",
                nameof(branch));

        } 
        else if (isDetachedHead && headCommit is null) 
        {
            throw new ArgumentException(
                "A detached HEAD must reference a commit.",
                nameof(headCommit));
        }

        ArgumentNullException.ThrowIfNull(gitFileStates);
        
        foreach (var gitFileState in gitFileStates) 
        {
            if (gitFileState == null)
            {
                throw new ArgumentException("The Git file states collection cannot contain null entries.",
                    nameof(gitFileStates));
            }
        }

        if (!isDirty && gitFileStates.Count > 0)
        {
            throw new ArgumentException(
                "The snapshot claims the repository is clean, " +
                "but changed file states were captured.",
                nameof(isDirty));

        } 
        else if (isDirty && gitFileStates.Count == 0) {
            throw new ArgumentException(
                "The snapshot claims the repository is dirty, " +
                "but no changed file states were captured.",
                nameof(isDirty));
        }        

        return new GitSnapshot(
            repositoryRoot,
            branch,
            headCommit,
            isDetachedHead,
            isDirty,
            gitFileStates);
    }

    private static void ValidateRequiredValue(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Cannot be empty or whitespace.",
                parameterName);
        }
    }
}
