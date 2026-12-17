using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.ProductSuppliers;

public interface IProductSupplierRepository
{
    Task<List<ProductSupplier>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid productId, Guid supplierId, CancellationToken cancellationToken);
    Task<bool> HasPreferredSupplierAsync(Guid productId, CancellationToken cancellationToken);
    void Add(ProductSupplier productSupplier);
}