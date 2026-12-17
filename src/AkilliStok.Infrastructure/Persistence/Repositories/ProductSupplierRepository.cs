using AkilliStok.Application.Features.ProductSuppliers;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories;

public class ProductSupplierRepository : IProductSupplierRepository
{
    private readonly AppDbContext _context;

    public ProductSupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<ProductSupplier>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken) =>
        _context.ProductSuppliers
            .AsNoTracking()
            .Include(ps => ps.Supplier)
            .Where(ps => ps.ProductId == productId)
            .OrderByDescending(ps => ps.IsPreferred)
            .ThenBy(ps => ps.UnitPrice)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(Guid productId, Guid supplierId, CancellationToken cancellationToken) =>
        _context.ProductSuppliers
            .AnyAsync(ps => ps.ProductId == productId && ps.SupplierId == supplierId, cancellationToken);

    public Task<bool> HasPreferredSupplierAsync(Guid productId, CancellationToken cancellationToken) =>
        _context.ProductSuppliers
            .AnyAsync(ps => ps.ProductId == productId && ps.IsPreferred, cancellationToken);

    public void Add(ProductSupplier productSupplier) => _context.ProductSuppliers.Add(productSupplier);
}