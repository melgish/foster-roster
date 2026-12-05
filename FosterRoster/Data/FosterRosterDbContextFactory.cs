using Microsoft.EntityFrameworkCore.Design;

namespace FosterRoster.Data;

[UsedImplicitly]
public sealed class FosterRosterDbContextFactory
    : IDesignTimeDbContextFactory<FosterRosterDbContext>
{
    private const string DefaultConnectionString = "Host=localhost;Database=mydb;Username=myuser;Password=mypassword";

    public FosterRosterDbContext CreateDbContext(string[] args)
    {
        string env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        IConfigurationRoot cfg = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false, true)
            .AddJsonFile($"appsettings.{env}.json", true, true)
            .Build();

        DbContextOptionsBuilder<FosterRosterDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(cfg.GetConnectionString("Default") ?? DefaultConnectionString);
        return new FosterRosterDbContext(optionsBuilder.Options);
    }
}
