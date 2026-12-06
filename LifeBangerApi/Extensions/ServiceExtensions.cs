using LifeBangerApi.Database;
using Microsoft.EntityFrameworkCore;

namespace LifeBangerApi.Extensions;

public static class ServiceExtensions
{
    /// <summary>
    /// Add Scalar Open Api
    /// </summary>
    public static void AddScalarOpenApi(this IServiceCollection services) { }

    public static void AddDatabaseConnection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DatabaseOptions:Url"));
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });
    }
}