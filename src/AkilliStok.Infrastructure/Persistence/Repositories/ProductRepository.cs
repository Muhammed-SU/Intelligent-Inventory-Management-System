using System;
using System.Collections.Generic;
using System.Text;
using AkilliStok.Application.Features.Products;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<Product>> GetAllAsync(CancellationToken cancellationToken) =>
            _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken) =>
            _context.Products.AnyAsync(p => p.Sku == sku, cancellationToken);

        public void Add(Product product) => _context.Products.Add(product);
    }
}
