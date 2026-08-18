using DevContextManager.Application.Projects;
using DevContextManager.Infrastructure.Persistence;
using DevContextManager.Infrastructure.Persistence.Repositories;
using DevContextManager.Infrastructure.Projects;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevContextManager.Infrastructure.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void RegistrationResolvesProjectCatalogServices()
    {
        string temporaryRoot = CreateTemporaryRoot();

        try
        {
            var databaseLocation =
                new SqliteDatabaseLocation(temporaryRoot);

            var services = new ServiceCollection();

            services.AddDevContextInfrastructure(
                databaseLocation);

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<ProjectCatalogService>();

            using ServiceProvider provider =
                services.BuildServiceProvider(
                    validateScopes: true);

            Assert.Same(
                databaseLocation,
                provider.GetRequiredService<
                    SqliteDatabaseLocation>());

            Assert.IsType<SqliteProjectRepository>(
                provider.GetRequiredService<
                    IProjectRepository>());

            Assert.IsType<FileSystemProjectDirectoryService>(
                provider.GetRequiredService<
                    IProjectDirectoryService>());

            Assert.NotNull(
                provider.GetRequiredService<
                    IDbContextFactory<DevContextDbContext>>());

            Assert.NotNull(
                provider.GetRequiredService<
                    DatabaseInitializer>());

            Assert.NotNull(
                provider.GetRequiredService<
                    ProjectCatalogService>());

            Assert.True(
                Directory.Exists(
                    databaseLocation.DatabaseDirectory));
        }
        finally
        {
            DeleteTemporaryRoot(temporaryRoot);
        }
    }

    [Fact]
    public async Task DatabaseInitializerAppliesPendingMigrations()
    {
        string temporaryRoot = CreateTemporaryRoot();

        try
        {
            var databaseLocation =
                new SqliteDatabaseLocation(temporaryRoot);

            var services = new ServiceCollection();

            services.AddDevContextInfrastructure(
                databaseLocation);

            using ServiceProvider provider =
                services.BuildServiceProvider(
                    validateScopes: true);

            DatabaseInitializer initializer =
                provider.GetRequiredService<
                    DatabaseInitializer>();

            await initializer.InitializeAsync();

            Assert.True(
                File.Exists(databaseLocation.DatabasePath));

            IDbContextFactory<DevContextDbContext> contextFactory =
                provider.GetRequiredService<
                    IDbContextFactory<DevContextDbContext>>();

            await using DevContextDbContext dbContext =
                await contextFactory.CreateDbContextAsync();

            IEnumerable<string> appliedMigrations =
                await dbContext.Database
                    .GetAppliedMigrationsAsync();

            string migration =
                Assert.Single(appliedMigrations);

            Assert.EndsWith(
                "_InitialProjectCatalog",
                migration);
        }
        finally
        {
            DeleteTemporaryRoot(temporaryRoot);
        }
    }

    private static string CreateTemporaryRoot()
    {
        return Path.Combine(
            Path.GetTempPath(),
            "DevContextManager.DependencyInjectionTests",
            Guid.NewGuid().ToString("N"));
    }

    private static void DeleteTemporaryRoot(
        string temporaryRoot)
    {
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(temporaryRoot))
        {
            Directory.Delete(
                temporaryRoot,
                recursive: true);
        }
    }
}
