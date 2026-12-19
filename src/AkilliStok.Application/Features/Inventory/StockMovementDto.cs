using AkilliStok.Domain.Enums;

namespace AkilliStok.Application.Features.Inventory;

public record StockMovementDto(
    Guid Id,
    Guid ProductId,
    Guid WarehouseId,
    StockMovementType Type,
    decimal Quantity,
    decimal BalanceAfter,
    string? Note,
    DateTime CreatedAt);