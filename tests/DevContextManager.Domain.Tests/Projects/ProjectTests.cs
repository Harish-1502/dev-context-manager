using DevContextManager.Domain.Projects;

namespace DevContextManager.Domain.Tests.Projects;

public sealed class ProjectTests
{
    [Fact]
    public void CreateStoresValidatedProjectDetails()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 17, 14, 30, 0, TimeSpan.Zero);

        Project project = Project.Create(
            "  Dev Context Manager  ",
            @"  C:\Projects\dev-context-manager  ",
            createdAt);

        Assert.NotEqual(Guid.Empty, project.Id);
        Assert.Equal("Dev Context Manager", project.Name);
        Assert.Equal(
            @"C:\Projects\dev-context-manager",
            project.RootPath);
        Assert.Equal(createdAt, project.CreatedAtUtc);
        Assert.Equal(createdAt, project.UpdatedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateRejectsInvalidName(string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            Project.Create(
                name!,
                @"C:\Projects\dev-context-manager",
                DateTimeOffset.UtcNow));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateRejectsInvalidRootPath(string? rootPath)
    {
        Assert.Throws<ArgumentException>(() =>
            Project.Create(
                "Dev Context Manager",
                rootPath!,
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void UpdateDetailsChangesEditableValuesAndUpdateTime()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 17, 14, 30, 0, TimeSpan.Zero);
        DateTimeOffset updatedAt = createdAt.AddHours(1);

        Project project = Project.Create(
            "Original name",
            @"C:\Projects\original",
            createdAt);

        project.UpdateDetails(
            "  Updated name  ",
            @"  C:\Projects\updated  ",
            updatedAt);

        Assert.Equal("Updated name", project.Name);
        Assert.Equal(@"C:\Projects\updated", project.RootPath);
        Assert.Equal(createdAt, project.CreatedAtUtc);
        Assert.Equal(updatedAt, project.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetailsRejectsTimeEarlierThanCreation()
    {
        DateTimeOffset createdAt =
            new(2026, 8, 17, 14, 30, 0, TimeSpan.Zero);

        Project project = Project.Create(
            "Dev Context Manager",
            @"C:\Projects\dev-context-manager",
            createdAt);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            project.UpdateDetails(
                "Updated name",
                @"C:\Projects\updated",
                createdAt.AddMinutes(-1)));
    }
}
