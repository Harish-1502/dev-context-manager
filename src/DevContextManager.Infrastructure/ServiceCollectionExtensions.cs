using DevContextManager.Application.Projects;
using DevContextManager.Infrastructure.Persistence;
using DevContextManager.Infrastructure.Persistence.Repositories;
using DevContextManager.Infrastructure.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevContextManager.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDevContextInfrastructure(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.AddDevContextInfrastructure(
            SqliteDatabaseLocation.CreateDefault());
    }

    public static IServiceCollection AddDevContextInfrastructure(
        this IServiceCollection services,
        SqliteDatabaseLocation databaseLocation)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(databaseLocation);

        string connectionString =
            databaseLocation.CreateConnectionString();

        services.AddSingleton(databaseLocation);

        services.AddDbContextFactory<DevContextDbContext>(
            options => options.UseSqlite(connectionString));

        services.AddSingleton<
            IProjectRepository,
            SqliteProjectRepository>();

        services.AddSingleton<
            IProjectDirectoryService,
            FileSystemProjectDirectoryService>();

        services.AddSingleton<DatabaseInitializer>();

        return services;
    }
}
