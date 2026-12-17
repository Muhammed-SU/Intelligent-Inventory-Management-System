using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Suppliers;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllAsync(CancellationToken cancellationToken);
    Task<Supplier?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> TaxNumberExistsAsync(string taxNumber, CancellationToken cancellationToken);
    void Add(Supplier supplier);
}