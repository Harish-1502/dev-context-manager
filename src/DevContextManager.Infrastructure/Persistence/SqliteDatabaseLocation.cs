using Microsoft.Data.Sqlite;

namespace DevContextManager.Infrastructure.Persistence;

public sealed class SqliteDatabaseLocation
{
    public const string ApplicationDirectoryName = "DevContextManager";
    public const string DatabaseFileName = "devcontext.db";

    private readonly string _localApplicationDataPath;

    public SqliteDatabaseLocation(string localApplicationDataPath)
    {
        if (string.IsNullOrWhiteSpace(localApplicationDataPath))
        {
            throw new ArgumentException(
                "The local application data path cannot be empty.",
                nameof(localApplicationDataPath));
        }

        _localApplicationDataPath =
            Path.GetFullPath(localApplicationDataPath);
    }

    public string DatabaseDirectory =>
        Path.Combine(
            _localApplicationDataPath,
            ApplicationDirectoryName);

    public string DatabasePath =>
        Path.Combine(
            DatabaseDirectory,
            DatabaseFileName);

    public static SqliteDatabaseLocation CreateDefault()
    {
        string localApplicationDataPath = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        return new SqliteDatabaseLocation(localApplicationDataPath);
    }

    public string CreateConnectionString()
    {
        Directory.CreateDirectory(DatabaseDirectory);

        var connectionStringBuilder = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate
        };

        return connectionStringBuilder.ToString();
    }
}
