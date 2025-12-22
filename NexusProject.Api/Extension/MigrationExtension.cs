using Microsoft.EntityFrameworkCore;
using NexusProject.Logic.Exceptions;
using NexusProject.Repo;

namespace NexusProject.Logic.Extension;

public static class MigrationExtensions
{
    public static async Task ApplyMigrations<TContext>(this IHost host)
        where TContext : NexusDbContext
    {
        using (var scope = host.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<TContext>>();
            var context = services.GetRequiredService<TContext>();

            try
            {
                await context.Database.EnsureCreatedAsync();
                var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    logger.LogInformation("Found {Count} penndings migrations. Applied...", pendingMigrations.Count());
                    await context.Database.MigrateAsync();
                    logger.LogInformation("Appliead migration.");
                }
            }
            catch (Exception ex)
            {
            
                logger.LogError(ex, "Error durring migrating db.");
                throw new GlobalException($"Error durring migrating db. {ex}");
            }
        }
    }
}