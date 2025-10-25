using Microsoft.EntityFrameworkCore;
using RestWithDotNet10.Model.Context;

namespace RestWithDotNet10.Configurations;

public static class DatabaseConfig
{
    public static IServiceCollection AddDatabaseConfiguration(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionString:MSSQL"];

        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentNullException("Connection string 'MSSQL' not found.");

        services.AddDbContext<MSSQLContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
