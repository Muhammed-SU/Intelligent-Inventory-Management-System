using System;
using System.Collections.Generic;
using System.Text;
using AkilliStok.Application.Features.Products;
using Microsoft.Extensions.DependencyInjection;

namespace AkilliStok.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ProductService>();
            return services;
        }
    }
}
