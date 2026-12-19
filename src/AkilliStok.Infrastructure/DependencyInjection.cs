using AkilliStok.Infrastructure.Persistence.Queries;
using AkilliStok.Application.Features.Inventory;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Application.Features.Categories;
using AkilliStok.Application.Features.Products;
using AkilliStok.Infrastructure.Persistence;
using AkilliStok.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AkilliStok.Application.Features.Suppliers;
using AkilliStok.Application.Features.ProductSuppliers;
using AkilliStok.Application.Features.Warehouses;

namespace AkilliStok.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IProductSupplierRepository, ProductSupplierRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IInventoryQueries, InventoryQueries>();
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        

        return services;
    }
}