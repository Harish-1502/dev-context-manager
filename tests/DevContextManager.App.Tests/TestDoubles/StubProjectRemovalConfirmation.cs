using DevContextManager.App.Services;

namespace DevContextManager.App.Tests.TestDoubles;

public sealed class StubProjectRemovalConfirmation
    : IProjectRemovalConfirmation
{
    private readonly bool _shouldConfirm;

    public StubProjectRemovalConfirmation(bool shouldConfirm = true)
    {
        _shouldConfirm = shouldConfirm;
    }

    public string? RequestedProjectName { get; private set; }

    public bool ConfirmRemoval(string projectName)
    {
        RequestedProjectName = projectName;
        return _shouldConfirm;
    }
}
