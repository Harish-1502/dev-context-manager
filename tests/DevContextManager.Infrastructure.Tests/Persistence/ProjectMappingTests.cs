using DevContextManager.Domain.Projects;
using DevContextManager.Infrastructure.Persistence;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DevContextManager.Infrastructure.Tests.Persistence;

public sealed class ProjectMappingTests
{
    [Fact]
    public void ProjectMappingDefinesExpectedSchema()
    {
        DbContextOptions<DevContextDbContext> options =
            new DbContextOptionsBuilder<DevContextDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

        using var dbContext = new DevContextDbContext(options);

        IEntityType entityType =
            dbContext.Model.FindEntityType(typeof(Project))
            ?? throw new InvalidOperationException(
                "The Project entity is not part of the EF Core model.");

        IKey primaryKey =
            entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException(
                "The Project entity does not have a primary key.");

        IProperty idProperty =
            entityType.FindProperty(nameof(Project.Id))
            ?? throw new InvalidOperationException(
                "The Project ID property is not mapped.");

        IProperty nameProperty =
            entityType.FindProperty(nameof(Project.Name))
            ?? throw new InvalidOperationException(
                "The Project name property is not mapped.");

        IProperty rootPathProperty =
            entityType.FindProperty(nameof(Project.RootPath))
            ?? throw new InvalidOperationException(
                "The Project root path property is not mapped.");

        Assert.Equal("Projects", entityType.GetTableName());
        Assert.Equal(
            nameof(Project.Id),
            Assert.Single(primaryKey.Properties).Name);
        Assert.Equal(ValueGenerated.Never, idProperty.ValueGenerated);
        Assert.False(nameProperty.IsNullable);
        Assert.False(rootPathProperty.IsNullable);

        IIndex rootPathIndex = entityType
            .GetIndexes()
            .Single(index =>
                index.Properties.Count == 1
                && index.Properties[0].Name == nameof(Project.RootPath));

        Assert.True(rootPathIndex.IsUnique);
    }

    [Fact]
    public async Task ProjectCanRoundTripThroughSqlite()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        DbContextOptions<DevContextDbContext> options =
            new DbContextOptionsBuilder<DevContextDbContext>()
                .UseSqlite(connection)
                .Options;

        DateTimeOffset createdAt =
            new(2026, 8, 17, 14, 30, 0, TimeSpan.Zero);

        Project original = Project.Create(
            "Dev Context Manager",
            @"C:\Projects\dev-context-manager",
            createdAt);

        await using (var writeContext = new DevContextDbContext(options))
        {
            await writeContext.Database.EnsureCreatedAsync();
            writeContext.Projects.Add(original);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = new DevContextDbContext(options);

        Project reloaded = await readContext.Projects.SingleAsync();

        Assert.Equal(original.Id, reloaded.Id);
        Assert.Equal(original.Name, reloaded.Name);
        Assert.Equal(original.RootPath, reloaded.RootPath);
        Assert.Equal(original.CreatedAtUtc, reloaded.CreatedAtUtc);
        Assert.Equal(original.UpdatedAtUtc, reloaded.UpdatedAtUtc);
    }

    [Fact]
    public async Task RootPathIndexIsCaseInsensitiveAndUnique()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        DbContextOptions<DevContextDbContext> options =
            new DbContextOptionsBuilder<DevContextDbContext>()
                .UseSqlite(connection)
                .Options;

        await using var dbContext = new DevContextDbContext(options);

        await dbContext.Database.EnsureCreatedAsync();

        dbContext.Projects.Add(Project.Create(
            "First project",
            @"C:\Projects\Example",
            DateTimeOffset.UtcNow));

        await dbContext.SaveChangesAsync();

        dbContext.Projects.Add(Project.Create(
            "Duplicate project",
            @"c:\projects\example",
            DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => dbContext.SaveChangesAsync());
    }
}
