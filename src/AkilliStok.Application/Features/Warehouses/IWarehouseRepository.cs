using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Warehouses;

public interface IWarehouseRepository
{
    Task<List<Warehouse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
    void Add(Warehouse warehouse);
}