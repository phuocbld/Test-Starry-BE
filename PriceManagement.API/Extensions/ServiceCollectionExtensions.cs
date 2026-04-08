using PriceManagement.Application.Interfaces;
using PriceManagement.Application.Services;

namespace PriceManagement.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPriceService, PriceService>();
        return services;
    }
}
