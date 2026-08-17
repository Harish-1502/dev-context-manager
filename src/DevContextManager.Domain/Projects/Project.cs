namespace DevContextManager.Domain.Projects;

public sealed class Project
{
    private Project()
    {
    }

    private Project(
        Guid id,
        string name,
        string rootPath,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        Name = name;
        RootPath = rootPath;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string RootPath { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static Project Create(
        string name,
        string rootPath,
        DateTimeOffset createdAtUtc)
    {
        string validatedName = ValidateRequired(name, nameof(name));
        string validatedRootPath = ValidateRequired(rootPath, nameof(rootPath));
        DateTimeOffset normalizedCreatedAtUtc = createdAtUtc.ToUniversalTime();

        return new Project(
            Guid.NewGuid(),
            validatedName,
            validatedRootPath,
            normalizedCreatedAtUtc);
    }

    public void UpdateDetails(
        string name,
        string rootPath,
        DateTimeOffset updatedAtUtc)
    {
        string validatedName = ValidateRequired(name, nameof(name));
        string validatedRootPath = ValidateRequired(rootPath, nameof(rootPath));
        DateTimeOffset normalizedUpdatedAtUtc = updatedAtUtc.ToUniversalTime();

        if (normalizedUpdatedAtUtc < CreatedAtUtc)
        {
            throw new ArgumentOutOfRangeException(
                nameof(updatedAtUtc),
                "The update time cannot be earlier than the creation time.");
        }

        Name = validatedName;
        RootPath = validatedRootPath;
        UpdatedAtUtc = normalizedUpdatedAtUtc;
    }

    private static string ValidateRequired(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "The value cannot be empty or whitespace.",
                parameterName);
        }

        return value.Trim();
    }
}
