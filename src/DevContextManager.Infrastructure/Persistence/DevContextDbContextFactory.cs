using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DevContextManager.Infrastructure.Persistence;

public sealed class DevContextDbContextFactory
    : IDesignTimeDbContextFactory<DevContextDbContext>
{
    public DevContextDbContext CreateDbContext(string[] args)
    {
        SqliteDatabaseLocation databaseLocation =
            SqliteDatabaseLocation.CreateDefault();

        var optionsBuilder =
            new DbContextOptionsBuilder<DevContextDbContext>();

        optionsBuilder.UseSqlite(
            databaseLocation.CreateConnectionString());

        return new DevContextDbContext(optionsBuilder.Options);
    }
}
