using AkilliStok.Application.Features.Inventory;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _context;

    public InventoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<InventoryItem?> GetItemAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken) =>
        _context.InventoryItems
            .FirstOrDefaultAsync(
                i => i.ProductId == productId && i.WarehouseId == warehouseId,
                cancellationToken);

    public void AddItem(InventoryItem item) => _context.InventoryItems.Add(item);

    public void AddMovement(StockMovement movement) => _context.StockMovements.Add(movement);
}