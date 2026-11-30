using Application.Interfaces;
using ContractManagement.Infrastructure.Persistence;
using ContractManagement.Infrastructure.Services;
using ContractManagement.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContractManagement.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) 
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("ContractManagementDb")));

        services.AddScoped<IContractRepository, ContractRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ICatalogItemRepository, CatalogItemRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        var timeZoneId = configuration["DateTime:TimeZone"];
        if (string.IsNullOrWhiteSpace(timeZoneId))
            throw new InvalidOperationException(
                "Configuration 'DateTime:TimeZone' is required.");

        var dateProvider = new SystemDateProvider(timeZoneId);
        services.AddSingleton<IDateProvider>(dateProvider);

        return services;
    }
}
