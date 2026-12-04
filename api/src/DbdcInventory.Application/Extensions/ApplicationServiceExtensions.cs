using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DbdcInventory.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
}
