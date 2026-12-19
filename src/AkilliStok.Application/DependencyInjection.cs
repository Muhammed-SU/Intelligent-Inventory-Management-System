using System;
using System.Collections.Generic;
using System.Text;
using AkilliStok.Application.Features.Products;
using Microsoft.Extensions.DependencyInjection;
using AkilliStok.Application.Features.Categories;
using AkilliStok.Application.Features.Suppliers;
using AkilliStok.Application.Features.ProductSuppliers;
using AkilliStok.Application.Features.Warehouses;
using AkilliStok.Application.Features.Inventory;

namespace AkilliStok.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ProductService>();
            services.AddScoped<CategoryService>();
            services.AddScoped<SupplierService>();
            services.AddScoped<ProductSupplierService>();
            services.AddScoped<WarehouseService>();
            services.AddScoped<InventoryService>();
            return services;
        }
    }
}
