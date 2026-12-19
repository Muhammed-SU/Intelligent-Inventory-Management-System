using AkilliStok.Domain.Common;
using AkilliStok.Domain.Enums;

namespace AkilliStok.Domain.Entities;

public class StockMovement : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }

    public Guid WarehouseId { get; private set; }
    public Warehouse? Warehouse { get; private set; }

    public StockMovementType Type { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string? Note { get; private set; }

    // Links a movement to what caused it: both halves of a transfer share the
    // same value; later it will point to a sales order or purchase order.
    public Guid? ReferenceId { get; private set; }

    private StockMovement() { }

    internal StockMovement(
        Guid productId,
        Guid warehouseId,
        StockMovementType type,
        decimal quantity,
        decimal balanceAfter,
        string? note,
        Guid? referenceId)
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        Type = type;
        Quantity = quantity;
        BalanceAfter = balanceAfter;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ReferenceId = referenceId;
    }
}