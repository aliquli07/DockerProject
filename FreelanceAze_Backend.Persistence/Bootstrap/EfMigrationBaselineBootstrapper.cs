using System.Data;
using System.Data.Common;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Bootstrap;

public static class EfMigrationBaselineBootstrapper
{
    private const string InitialMigrationId = "20260410232831_InitialCreate";
    private const string ProductVersion = "8.0.0";

    private static readonly string[] SentinelTables =
    {
        "AppMedias",
        "AspNetUsers",
        "JobPosts"
    };

    public static async Task EnsureInitialCreateBaselineAsync(AppDbContext dbContext)
    {
        var allMigrations = dbContext.Database.GetMigrations().ToList();
        if (!allMigrations.Contains(InitialMigrationId, StringComparer.OrdinalIgnoreCase))
        {
            return;
        }

        // On a truly clean reset the database does not exist yet.
        // Let EF create it through the normal migration pipeline instead of failing early here.
        if (!await dbContext.Database.CanConnectAsync())
        {
            return;
        }

        var appliedMigrations = dbContext.Database.GetAppliedMigrations().ToList();
        if (appliedMigrations.Contains(InitialMigrationId, StringComparer.OrdinalIgnoreCase))
        {
            return;
        }

        var connection = dbContext.Database.GetDbConnection();
        var shouldCloseConnection = connection.State != ConnectionState.Open;

        if (shouldCloseConnection)
        {
            await connection.OpenAsync();
        }

        try
        {
            var existingTableCount = 0;

            foreach (var tableName in SentinelTables)
            {
                if (await TableExistsAsync(connection, tableName))
                {
                    existingTableCount++;
                }
            }

            if (existingTableCount == 0)
            {
                return;
            }

            await EnsureHistoryTableExistsAsync(connection);

            if (!await MigrationEntryExistsAsync(connection, InitialMigrationId))
            {
                await InsertMigrationEntryAsync(connection, InitialMigrationId, ProductVersion);
            }
        }
        finally
        {
            if (shouldCloseConnection)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static async Task<bool> TableExistsAsync(DbConnection connection, string tableName)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(1)
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @tableName
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }

    private static async Task EnsureHistoryTableExistsAsync(DbConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[__EFMigrationsHistory](
                    [MigrationId] nvarchar(150) NOT NULL,
                    [ProductVersion] nvarchar(32) NOT NULL,
                    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
                );
            END;
            """;

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<bool> MigrationEntryExistsAsync(DbConnection connection, string migrationId)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(1)
            FROM [dbo].[__EFMigrationsHistory]
            WHERE [MigrationId] = @migrationId
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@migrationId";
        parameter.Value = migrationId;
        command.Parameters.Add(parameter);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }

    private static async Task InsertMigrationEntryAsync(DbConnection connection, string migrationId, string productVersion)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO [dbo].[__EFMigrationsHistory]([MigrationId], [ProductVersion])
            VALUES (@migrationId, @productVersion)
            """;

        var migrationParameter = command.CreateParameter();
        migrationParameter.ParameterName = "@migrationId";
        migrationParameter.Value = migrationId;
        command.Parameters.Add(migrationParameter);

        var versionParameter = command.CreateParameter();
        versionParameter.ParameterName = "@productVersion";
        versionParameter.Value = productVersion;
        command.Parameters.Add(versionParameter);

        await command.ExecuteNonQueryAsync();
    }
}
