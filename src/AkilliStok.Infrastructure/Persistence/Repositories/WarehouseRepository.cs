using AkilliStok.Application.Features.Warehouses;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories;

public class WarehouseRepository : IWarehouseRepository
{
    private readonly AppDbContext _context;

    public WarehouseRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Warehouse>> GetAllAsync(CancellationToken cancellationToken) =>
        _context.Warehouses
            .AsNoTracking()
            .OrderBy(w => w.Code)
            .ToListAsync(cancellationToken);

    public Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Warehouses
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken) =>
        _context.Warehouses.AnyAsync(w => w.Code == code, cancellationToken);

    public void Add(Warehouse warehouse) => _context.Warehouses.Add(warehouse);
}