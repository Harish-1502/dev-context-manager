using DevContextManager.Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace DevContextManager.Infrastructure.Persistence;

public sealed class DevContextDbContext(
    DbContextOptions<DevContextDbContext> options)
    : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DevContextDbContext).Assembly);
    }
}
