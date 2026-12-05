using ApplicationMesApi.Security;
using ApplicationMesApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ApplicationMesApi.Data;

public sealed class MesDbContextFactory : IDesignTimeDbContextFactory<MesDbContext>
{
    // Used only when appsettings.json is not present (for example, in some CI
    // scenarios). The normal path reads and decrypts the configured value.
    private const string FallbackConnectionString =
        "Server=localhost;Database=ApplicationMES;Trusted_Connection=True;TrustServerCertificate=True";

    public MesDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var payload = configuration.GetConnectionString(ConnectionStringProtector.ConnectionStringName);
        var publicKey = configuration[ConnectionStringProtector.PublicKeyPath];

        var connectionString =
            ConnectionStringProtector.TryDecrypt(publicKey, payload, out var decrypted)
                ? decrypted
                : payload ?? FallbackConnectionString;

        var optionsBuilder = new DbContextOptionsBuilder<MesDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new MesDbContext(optionsBuilder.Options, new DesignTimeCurrentUserService());
    }

    private sealed class DesignTimeCurrentUserService : ICurrentUserService
    {
        public string Username => "SystemAdmin";
    }
}
