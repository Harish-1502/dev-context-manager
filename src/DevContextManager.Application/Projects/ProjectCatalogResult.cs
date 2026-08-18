namespace DevContextManager.Application.Projects;

public sealed class ProjectCatalogResult<T>
{
    internal ProjectCatalogResult(
        bool isSuccess,
        T? value,
        ProjectCatalogError? error,
        string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public ProjectCatalogError? Error { get; }

    public string? ErrorMessage { get; }
}
