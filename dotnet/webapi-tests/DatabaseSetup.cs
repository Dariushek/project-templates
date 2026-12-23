#if (postgres)
using Npgsql;
using Testcontainers.PostgreSql;
#endif
#if (mssql)
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;
#endif

namespace RsTests;

/// <summary>One container per test run, one empty database per test.</summary>
internal static class DatabaseSetup
{
#if (postgres)
    private const string Image = "postgres:18.1-alpine";
    private static PostgreSqlContainer? container;
#endif
#if (mssql)
    private const string Image = "mcr.microsoft.com/mssql/server:2025-latest";
    private static MsSqlContainer? container;
#endif
    private static string rootConnectionString = null!;

    [Before(Assembly)]
    public static async Task StartAsync()
    {
        // Data on tmpfs: nothing outlives the run, so nothing needs the disk.
#if (postgres)
        container = new PostgreSqlBuilder(Image)
            .WithTmpfsMount("/var/lib/postgresql")
            .Build();
#endif
#if (mssql)
        container = new MsSqlBuilder(Image)
            .WithTmpfsMount("/var/opt/mssql/data")
            .WithTmpfsMount("/var/opt/mssql/log")
            .WithTmpfsMount("/var/opt/mssql/secrets")
            .Build();
#endif

        await container.StartAsync();
        rootConnectionString = container.GetConnectionString();
    }

    [After(Assembly)]
    public static async Task StopAsync()
    {
        if (container is { })
        {
            await container.DisposeAsync();
        }
    }

    /// <summary>
    /// Creates an empty database and returns its connection string.
    /// Over a connection, never through the container's shell, so a container the tests did not start works too.
    /// </summary>
    public static async Task<string> CreateDatabaseAsync()
    {
        var name = $"test_{Guid.NewGuid():N}";
#if (postgres)
        await using var connection = new NpgsqlConnection(rootConnectionString);
        await connection.OpenAsync();
#pragma warning disable CA2100 // The name is a generated GUID, never input.
        await using var command = new NpgsqlCommand($"CREATE DATABASE \"{name}\"", connection);
#pragma warning restore CA2100
        await command.ExecuteNonQueryAsync();

        return new NpgsqlConnectionStringBuilder(rootConnectionString) { Database = name }.ConnectionString;
#endif
#if (mssql)
        await using var connection = new SqlConnection(rootConnectionString);
        await connection.OpenAsync();
#pragma warning disable CA2100 // The name is a generated GUID, never input.
        await using var command = new SqlCommand($"CREATE DATABASE [{name}]", connection);
#pragma warning restore CA2100
        await command.ExecuteNonQueryAsync();

        return new SqlConnectionStringBuilder(rootConnectionString) { InitialCatalog = name }.ConnectionString;
#endif
    }
}
