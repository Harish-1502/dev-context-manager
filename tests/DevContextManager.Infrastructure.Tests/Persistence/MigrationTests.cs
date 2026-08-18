using DevContextManager.Domain.Projects;
using DevContextManager.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevContextManager.Infrastructure.Tests.Persistence;

public sealed class MigrationTests
{
    [Fact]
    public async Task InitialMigrationCreatesProjectCatalogSchema()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        DbContextOptions<DevContextDbContext> options =
            new DbContextOptionsBuilder<DevContextDbContext>()
                .UseSqlite(connection)
                .Options;

        await using var dbContext =
            new DevContextDbContext(options);

        await dbContext.Database.MigrateAsync();

        IEnumerable<string> appliedMigrations =
            await dbContext.Database.GetAppliedMigrationsAsync();

        string appliedMigration =
            Assert.Single(appliedMigrations);

        Assert.EndsWith(
            "_InitialProjectCatalog",
            appliedMigration);

        long projectsTableCount = await ExecuteCountAsync(
            connection,
            """
            SELECT COUNT(*)
            FROM sqlite_master
            WHERE type = 'table'
              AND name = 'Projects';
            """);

        Assert.Equal(1, projectsTableCount);

        long projectColumnCount = await ExecuteCountAsync(
            connection,
            """
            SELECT COUNT(*)
            FROM pragma_table_info('Projects')
            WHERE name IN (
                'Id',
                'Name',
                'RootPath',
                'CreatedAtUtc',
                'UpdatedAtUtc'
            );
            """);

        Assert.Equal(5, projectColumnCount);

        long uniqueRootPathIndexCount = await ExecuteCountAsync(
            connection,
            """
            SELECT COUNT(*)
            FROM pragma_index_list('Projects')
            WHERE name = 'IX_Projects_RootPath'
              AND "unique" = 1;
            """);

        Assert.Equal(1, uniqueRootPathIndexCount);

        DateTimeOffset createdAt =
            new(2026, 8, 18, 20, 30, 0, TimeSpan.Zero);

        dbContext.Projects.Add(Project.Create(
            "First project",
            @"C:\Projects\Example",
            createdAt));

        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();

        dbContext.Projects.Add(Project.Create(
            "Duplicate project",
            @"c:\projects\example",
            createdAt));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => dbContext.SaveChangesAsync());
    }

    private static async Task<long> ExecuteCountAsync(
        SqliteConnection connection,
        string commandText)
    {
        await using SqliteCommand command =
            connection.CreateCommand();

        command.CommandText = commandText;

        object? result = await command.ExecuteScalarAsync();

        return Assert.IsType<long>(result);
    }
}
