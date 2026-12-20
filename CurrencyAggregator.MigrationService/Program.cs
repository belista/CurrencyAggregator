using CurrencyAggregator.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
    }));

using var host = builder.Build();
var logger = host.Services.GetRequiredService<ILogger<Program>>();

const int maxRetries = 5;
for (int attempt = 1; attempt <= maxRetries; attempt++)
{
    try
    {
        logger.LogInformation("Attempting to apply database migrations ({Attempt}/{MaxRetries})...", attempt, maxRetries);

        using var scope = host.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        logger.LogInformation("Database migrations applied successfully.");
        return 0;
    }
    catch (Exception ex) when (attempt < maxRetries)
    {
        logger.LogWarning(ex, "Database is not ready yet. Retrying in 3 seconds...");
        await Task.Delay(TimeSpan.FromSeconds(3));
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "Critical error occurred while applying database migrations.");
        return 1;
    }
}

return 1;
