using DevContextManager.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;

namespace DevContextManager.Infrastructure.Tests.Persistence;

public sealed class SqliteDatabaseLocationTests
{
    [Fact]
    public void LocationUsesProvidedLocalApplicationDataPath()
    {
        string localApplicationDataPath = Path.Combine(
            Path.GetTempPath(),
            "custom-local-app-data");

        var location =
            new SqliteDatabaseLocation(localApplicationDataPath);

        Assert.Equal(
            Path.Combine(
                Path.GetFullPath(localApplicationDataPath),
                SqliteDatabaseLocation.ApplicationDirectoryName),
            location.DatabaseDirectory);

        Assert.Equal(
            Path.Combine(
                Path.GetFullPath(localApplicationDataPath),
                SqliteDatabaseLocation.ApplicationDirectoryName,
                SqliteDatabaseLocation.DatabaseFileName),
            location.DatabasePath);
    }

    [Fact]
    public void DefaultLocationUsesOperatingSystemLocalApplicationData()
    {
        string expectedLocalApplicationData =
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

        SqliteDatabaseLocation location =
            SqliteDatabaseLocation.CreateDefault();

        Assert.Equal(
            Path.Combine(
                expectedLocalApplicationData,
                SqliteDatabaseLocation.ApplicationDirectoryName,
                SqliteDatabaseLocation.DatabaseFileName),
            location.DatabasePath);
    }

    [Fact]
    public void CreateConnectionStringCreatesDirectoryAndUsesDatabasePath()
    {
        string temporaryRoot = Path.Combine(
            Path.GetTempPath(),
            "DevContextManager.Tests",
            Guid.NewGuid().ToString("N"));

        try
        {
            var location =
                new SqliteDatabaseLocation(temporaryRoot);

            Assert.False(
                Directory.Exists(location.DatabaseDirectory));

            string connectionString =
                location.CreateConnectionString();

            Assert.True(
                Directory.Exists(location.DatabaseDirectory));

            var connectionStringBuilder =
                new SqliteConnectionStringBuilder(connectionString);

            Assert.Equal(
                location.DatabasePath,
                connectionStringBuilder.DataSource);

            Assert.Equal(
                SqliteOpenMode.ReadWriteCreate,
                connectionStringBuilder.Mode);
        }
        finally
        {
            if (Directory.Exists(temporaryRoot))
            {
                Directory.Delete(temporaryRoot, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ConstructorRejectsInvalidPath(string? path)
    {
        Assert.Throws<ArgumentException>(
            () => new SqliteDatabaseLocation(path!));
    }
}
