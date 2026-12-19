namespace AkilliStok.Application.Features.Inventory;

public record StockLevelDto(
    Guid ProductId,
    string Sku,
    string ProductName,
    Guid WarehouseId,
    string WarehouseCode,
    string WarehouseName,
    decimal QuantityOnHand,
    DateTime UpdatedAt);