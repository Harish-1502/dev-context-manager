using Microsoft.EntityFrameworkCore;

namespace DevContextManager.Infrastructure.Persistence;

public sealed class DatabaseInitializer
{
    private readonly IDbContextFactory<DevContextDbContext>
        _dbContextFactory;

    public DatabaseInitializer(
        IDbContextFactory<DevContextDbContext> dbContextFactory)
    {
        ArgumentNullException.ThrowIfNull(dbContextFactory);

        _dbContextFactory = dbContextFactory;
    }

    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        await dbContext.Database.MigrateAsync(
            cancellationToken);
    }
}
