using AkilliStok.Application.Features.Suppliers;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Supplier>> GetAllAsync(CancellationToken cancellationToken) =>
        _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

    public Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> TaxNumberExistsAsync(string taxNumber, CancellationToken cancellationToken) =>
        _context.Suppliers.AnyAsync(s => s.TaxNumber == taxNumber, cancellationToken);

    public void Add(Supplier supplier) => _context.Suppliers.Add(supplier);
}