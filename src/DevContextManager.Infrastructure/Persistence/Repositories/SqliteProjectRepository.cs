using DevContextManager.Application.Projects;
using DevContextManager.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace DevContextManager.Infrastructure.Persistence.Repositories;

public sealed class SqliteProjectRepository : IProjectRepository
{
    private readonly IDbContextFactory<DevContextDbContext>
        _dbContextFactory;

    public SqliteProjectRepository(
        IDbContextFactory<DevContextDbContext> dbContextFactory)
    {
        ArgumentNullException.ThrowIfNull(dbContextFactory);

        _dbContextFactory = dbContextFactory;
    }

    public async Task AddAsync(
        Project project,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);

        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        dbContext.Projects.Add(project);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await dbContext.Projects
            .AsNoTracking()
            .SingleOrDefaultAsync(
                project => project.Id == projectId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        return await dbContext.Projects
            .AsNoTracking()
            .OrderBy(project => project.Name)
            .ThenBy(project => project.RootPath)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Project project,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);

        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        dbContext.Projects.Update(project);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        int deletedCount = await dbContext.Projects
            .Where(project => project.Id == projectId)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedCount > 0;
    }

    public async Task<bool> ExistsByRootPathAsync(
        string rootPath,
        Guid? excludedProjectId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);

        await using DevContextDbContext dbContext =
            await _dbContextFactory.CreateDbContextAsync(
                cancellationToken);

        IQueryable<Project> query = dbContext.Projects
            .AsNoTracking()
            .Where(project => project.RootPath == rootPath);

        if (excludedProjectId.HasValue)
        {
            query = query.Where(
                project => project.Id != excludedProjectId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}
