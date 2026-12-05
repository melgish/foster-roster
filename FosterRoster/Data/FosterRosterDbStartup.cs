using FosterRoster.Features.Account;
using Microsoft.AspNetCore.Identity;

namespace FosterRoster.Data;

public static class FosterRosterDbStartup
{

    private static SetupConfig GetSetupConfig(IHost app)
    {
        SetupConfig config = new();
        app.Services.GetRequiredService<IConfiguration>().Bind(config);
        return config;
    }

    private static async Task<bool> MigrateDatabaseAsync(IHost app, SetupConfig cfg)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        FosterRosterDbContext db = scope.ServiceProvider.GetRequiredService<FosterRosterDbContext>();
        if (!await db.Database.CanConnectAsync())
        {
            // Database is not accepting connections.
            return false;
        }

        string[] migrations = [.. await db.Database.GetPendingMigrationsAsync()];
        if (migrations.Length == 0)
        {
            // Database is up to date.
            return true;
        }

        if (!cfg.AutoMigrate)
        {
            // Auto-migration is not enabled.
            return false;
        }

        await db.Database.MigrateAsync();
        return true;
    }

    private static async Task<bool> SeedInitialAdminUser(IHost app, SetupConfig cfg)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        UserManager<ApplicationUser> manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await manager.Users.AnyAsync())
        {
            return true;
        }

        if (string.IsNullOrEmpty(cfg.FirstUserEmail) || string.IsNullOrEmpty(cfg.FirstUserPassword))
        {
            // No initial user data provided.
            return false;
        }

        ApplicationUser user = new() { UserName = cfg.FirstUserEmail, Email = cfg.FirstUserEmail, EmailConfirmed = true };

        IdentityResult rs = await manager.CreateAsync(user, cfg.FirstUserPassword);
        if (!rs.Succeeded)
        {
            // Failed to create the user.
            return false;
        }

        rs = await manager.AddToRoleAsync(user, "Admin");
        return rs.Succeeded;
    }

    extension(IHost app)
    {
        /// <summary>
        ///     Make sure that database is up to date and has a user
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckDatabaseReadyAsync()
        {
            SetupConfig cfg = GetSetupConfig(app);
            bool databaseReady = await MigrateDatabaseAsync(app, cfg);
            return databaseReady && await SeedInitialAdminUser(app, cfg);
        }
    }

    private class SetupConfig
    {
        public bool AutoMigrate { get; [UsedImplicitly] init; }
        public string? FirstUserEmail { get; [UsedImplicitly] init; }
        public string? FirstUserPassword { get; [UsedImplicitly] init; }
    }
}
