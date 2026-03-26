using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Infrastructure.Logging;
using CaSoft.StaffActivity.Infrastructure.Persistence;
using CaSoft.StaffActivity.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CaSoft.StaffActivity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<StaffActivityDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IActiviteRepository, ActiviteRepository>();
        services.AddSingleton<IMcpAuditLogger, McpAuditLogger>();

        return services;
    }
}
