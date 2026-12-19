using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Inventory;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetItemAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken);
    void AddItem(InventoryItem item);
    void AddMovement(StockMovement movement);
}