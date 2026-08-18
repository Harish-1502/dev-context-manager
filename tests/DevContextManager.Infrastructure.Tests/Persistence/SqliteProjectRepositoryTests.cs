using DevContextManager.Domain.Projects;
using DevContextManager.Infrastructure.Persistence;
using DevContextManager.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevContextManager.Infrastructure.Tests.Persistence;

public sealed class SqliteProjectRepositoryTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 8, 18, 21, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task AddAndGetByIdPersistProjectAcrossContexts()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        Project original = Project.Create(
            "Dev Context Manager",
            @"C:\Projects\dev-context-manager",
            CreatedAt);

        await database.Repository.AddAsync(original);

        Project reloaded =
            await database.Repository.GetByIdAsync(original.Id)
            ?? throw new InvalidOperationException(
                "The saved project was not found.");

        Assert.NotSame(original, reloaded);
        Assert.Equal(original.Id, reloaded.Id);
        Assert.Equal(original.Name, reloaded.Name);
        Assert.Equal(original.RootPath, reloaded.RootPath);
        Assert.Equal(original.CreatedAtUtc, reloaded.CreatedAtUtc);
        Assert.Equal(original.UpdatedAtUtc, reloaded.UpdatedAtUtc);
    }

    [Fact]
    public async Task ListReturnsProjectsOrderedByName()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        await database.Repository.AddAsync(Project.Create(
            "Bravo",
            @"C:\Projects\bravo",
            CreatedAt));

        await database.Repository.AddAsync(Project.Create(
            "Alpha",
            @"C:\Projects\alpha",
            CreatedAt));

        IReadOnlyList<Project> projects =
            await database.Repository.ListAsync();

        Assert.Collection(
            projects,
            project => Assert.Equal("Alpha", project.Name),
            project => Assert.Equal("Bravo", project.Name));
    }

    [Fact]
    public async Task UpdatePersistsChangedProjectDetails()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        Project project = Project.Create(
            "Original name",
            @"C:\Projects\original",
            CreatedAt);

        await database.Repository.AddAsync(project);

        DateTimeOffset updatedAt = CreatedAt.AddHours(1);

        project.UpdateDetails(
            "Updated name",
            @"C:\Projects\updated",
            updatedAt);

        await database.Repository.UpdateAsync(project);

        Project reloaded =
            await database.Repository.GetByIdAsync(project.Id)
            ?? throw new InvalidOperationException(
                "The updated project was not found.");

        Assert.Equal("Updated name", reloaded.Name);
        Assert.Equal(@"C:\Projects\updated", reloaded.RootPath);
        Assert.Equal(CreatedAt, reloaded.CreatedAtUtc);
        Assert.Equal(updatedAt, reloaded.UpdatedAtUtc);
    }

    [Fact]
    public async Task DeleteReturnsWhetherProjectExisted()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        Project project = Project.Create(
            "Dev Context Manager",
            @"C:\Projects\dev-context-manager",
            CreatedAt);

        await database.Repository.AddAsync(project);

        bool firstDelete =
            await database.Repository.DeleteAsync(project.Id);

        Project? deletedProject =
            await database.Repository.GetByIdAsync(project.Id);

        bool secondDelete =
            await database.Repository.DeleteAsync(project.Id);

        Assert.True(firstDelete);
        Assert.Null(deletedProject);
        Assert.False(secondDelete);
    }

    [Fact]
    public async Task ExistsByRootPathIsCaseInsensitive()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        Project project = Project.Create(
            "Example",
            @"C:\Projects\Example",
            CreatedAt);

        await database.Repository.AddAsync(project);

        Assert.True(
            await database.Repository.ExistsByRootPathAsync(
                @"c:\projects\example"));

        Assert.False(
            await database.Repository.ExistsByRootPathAsync(
                @"C:\Projects\Different"));
    }

    [Fact]
    public async Task ExistsByRootPathCanExcludeProject()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        Project project = Project.Create(
            "Example",
            @"C:\Projects\Example",
            CreatedAt);

        await database.Repository.AddAsync(project);

        Assert.True(
            await database.Repository.ExistsByRootPathAsync(
                project.RootPath));

        Assert.False(
            await database.Repository.ExistsByRootPathAsync(
                project.RootPath,
                project.Id));
    }

    [Fact]
    public async Task AddRejectsDuplicateRootPathWithDifferentCasing()
    {
        await using RepositoryTestDatabase database =
            await RepositoryTestDatabase.CreateAsync();

        await database.Repository.AddAsync(Project.Create(
            "First project",
            @"C:\Projects\Example",
            CreatedAt));

        Project duplicate = Project.Create(
            "Duplicate project",
            @"c:\projects\example",
            CreatedAt);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => database.Repository.AddAsync(duplicate));
    }

    private sealed class RepositoryTestDatabase : IAsyncDisposable
    {
        private readonly string _temporaryDirectory;

        private RepositoryTestDatabase(
            string temporaryDirectory,
            SqliteProjectRepository repository)
        {
            _temporaryDirectory = temporaryDirectory;
            Repository = repository;
        }

        public SqliteProjectRepository Repository { get; }

        public static async Task<RepositoryTestDatabase> CreateAsync()
        {
            string temporaryDirectory = Path.Combine(
                Path.GetTempPath(),
                "DevContextManager.RepositoryTests",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(temporaryDirectory);

            string databasePath = Path.Combine(
                temporaryDirectory,
                "repository-tests.db");

            var connectionStringBuilder =
                new SqliteConnectionStringBuilder
                {
                    DataSource = databasePath,
                    Mode = SqliteOpenMode.ReadWriteCreate
                };

            DbContextOptions<DevContextDbContext> options =
                new DbContextOptionsBuilder<DevContextDbContext>()
                    .UseSqlite(connectionStringBuilder.ToString())
                    .Options;

            await using (var dbContext =
                new DevContextDbContext(options))
            {
                await dbContext.Database.MigrateAsync();
            }

            var contextFactory =
                new TestDbContextFactory(options);

            var repository =
                new SqliteProjectRepository(contextFactory);

            return new RepositoryTestDatabase(
                temporaryDirectory,
                repository);
        }

        public ValueTask DisposeAsync()
        {
            SqliteConnection.ClearAllPools();

            if (Directory.Exists(_temporaryDirectory))
            {
                Directory.Delete(
                    _temporaryDirectory,
                    recursive: true);
            }

            return ValueTask.CompletedTask;
        }
    }

    private sealed class TestDbContextFactory
        : IDbContextFactory<DevContextDbContext>
    {
        private readonly DbContextOptions<DevContextDbContext>
            _options;

        public TestDbContextFactory(
            DbContextOptions<DevContextDbContext> options)
        {
            _options = options;
        }

        public DevContextDbContext CreateDbContext()
        {
            return new DevContextDbContext(_options);
        }

        public Task<DevContextDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(CreateDbContext());
        }
    }
}
