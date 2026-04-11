using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FreelanceAze_Backend.Persistence.Context;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var solutionRoot = ResolveSolutionRoot();
        LoadDotEnv(solutionRoot);

        var connectionString = ResolveConnectionString(solutionRoot);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("A SQL Server connection string could not be resolved for design-time operations.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        var dbContext = new AppDbContext(optionsBuilder.Options);
        Bootstrap.EfMigrationBaselineBootstrapper.EnsureInitialCreateBaselineAsync(dbContext).GetAwaiter().GetResult();

        return dbContext;
    }

    private static string ResolveSolutionRoot()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "FreelanceAze_Backend.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return Directory.GetCurrentDirectory();
    }

    private static void LoadDotEnv(string solutionRoot)
    {
        var envPath = Path.Combine(solutionRoot, ".env");
        if (!File.Exists(envPath))
        {
            return;
        }

        foreach (var rawLine in File.ReadAllLines(envPath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim().Trim('"');

            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }

            if (key.Equals("SQLSERVER_CONNECTION_STRING", StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ConnectionStrings__SqlServer")))
            {
                Environment.SetEnvironmentVariable("ConnectionStrings__SqlServer", value);
            }
        }
    }

    private static string ResolveConnectionString(string solutionRoot)
    {
        var environmentValue = Environment.GetEnvironmentVariable("ConnectionStrings__SqlServer");
        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            return environmentValue;
        }

        var aliasValue = Environment.GetEnvironmentVariable("SQLSERVER_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(aliasValue))
        {
            return aliasValue;
        }

        var apiDirectory = Path.Combine(solutionRoot, "FreelanceAze_Backend.Api");
        foreach (var fileName in new[] { "appsettings.Development.json", "appsettings.json" })
        {
            var filePath = Path.Combine(apiDirectory, fileName);
            if (!File.Exists(filePath))
            {
                continue;
            }

            using var document = JsonDocument.Parse(File.ReadAllText(filePath));
            if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) &&
                connectionStrings.TryGetProperty("SqlServer", out var sqlServerElement))
            {
                var connectionString = sqlServerElement.GetString();
                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    return connectionString;
                }
            }
        }

        return string.Empty;
    }
}
