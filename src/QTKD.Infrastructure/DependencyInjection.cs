using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QTKD.Infrastructure.Persistence;

namespace QTKD.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Đăng ký DbContext PostgreSQL cho tầng Infrastructure.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<QtkdDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(QtkdDbContext).Assembly.FullName)));

        return services;
    }
}
