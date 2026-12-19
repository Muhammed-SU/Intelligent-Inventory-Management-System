using AkilliStok.Domain.Enums;

namespace AkilliStok.Application.Features.Inventory;

public record StockMovementHistoryDto(
    Guid Id,
    DateTime CreatedAt,
    StockMovementType Type,
    Guid ProductId,
    string Sku,
    string ProductName,
    Guid WarehouseId,
    string WarehouseCode,
    decimal Quantity,
    decimal BalanceAfter,
    string? Note,
    Guid? ReferenceId);