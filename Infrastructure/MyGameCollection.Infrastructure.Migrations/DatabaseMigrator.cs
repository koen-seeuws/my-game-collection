using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MyGameCollection.Infrastructure.Migrations;

/// <summary>
/// Brings the database schema up to date with FluentMigrator. The migrations in the Versions folder are the only
/// place the schema is defined; the applied ones are tracked in the VersionInfo table.
/// </summary>
public static class DatabaseMigrator
{
    public static void MigrateUp(string connectionString, DatabaseProvider provider, ILoggerFactory? loggerFactory = null)
    {
        var services = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(runner =>
            {
                if (provider == DatabaseProvider.Postgres)
                    runner.AddPostgres15_0();
                else
                    runner.AddSQLite();

                runner.WithGlobalConnectionString(connectionString)
                    .ScanIn(typeof(DatabaseMigrator).Assembly).For.Migrations();
            });

        if (loggerFactory is not null)
            services.AddSingleton(loggerFactory);
        services.AddLogging();

        using var serviceProvider = services.BuildServiceProvider();
        serviceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();

        var versions = serviceProvider.GetRequiredService<IVersionLoader>();
        versions.LoadVersionInfo();
        serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DatabaseMigrator))
            .LogInformation("The database schema is up to date, at version {SchemaVersion}.", versions.VersionInfo.Latest());
    }
}
