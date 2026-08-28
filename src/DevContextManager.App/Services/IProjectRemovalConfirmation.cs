namespace DevContextManager.App.Services;

public interface IProjectRemovalConfirmation
{
    bool ConfirmRemoval(string projectName);
}