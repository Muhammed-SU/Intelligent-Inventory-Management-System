using AkilliStok.Domain.Common;
using AkilliStok.Domain.Enums;
using AkilliStok.Domain.Exceptions;

namespace AkilliStok.Domain.Entities;

public class InventoryItem : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }

    public Guid WarehouseId { get; private set; }
    public Warehouse? Warehouse { get; private set; }

    public decimal QuantityOnHand { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Mapped to PostgreSQL's xmin system column for optimistic concurrency.
    public uint Version { get; private set; }

    private InventoryItem() { }

    public InventoryItem(Guid productId, Guid warehouseId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("A product is required.", nameof(productId));
        }

        if (warehouseId == Guid.Empty)
        {
            throw new ArgumentException("A warehouse is required.", nameof(warehouseId));
        }

        ProductId = productId;
        WarehouseId = warehouseId;
        QuantityOnHand = 0;
        UpdatedAt = CreatedAt;
    }

    public StockMovement AddStock(StockMovementType type, decimal quantity, string? note)
    {
        if (!type.IsInbound())
        {
            throw new DomainException($"'{type}' cannot be used to add stock.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        QuantityOnHand += quantity;
        UpdatedAt = DateTime.UtcNow;

        return new StockMovement(ProductId, WarehouseId, type, quantity, QuantityOnHand, note);
    }

    public StockMovement RemoveStock(StockMovementType type, decimal quantity, string? note)
    {
        if (type.IsInbound())
        {
            throw new DomainException($"'{type}' cannot be used to remove stock.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > QuantityOnHand)
        {
            throw new DomainException(
                $"Insufficient stock. Available: {QuantityOnHand}, requested: {quantity}.");
        }

        QuantityOnHand -= quantity;
        UpdatedAt = DateTime.UtcNow;

        return new StockMovement(ProductId, WarehouseId, type, -quantity, QuantityOnHand, note);
    }
}