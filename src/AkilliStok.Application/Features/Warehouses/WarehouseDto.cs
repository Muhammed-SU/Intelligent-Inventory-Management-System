namespace AkilliStok.Application.Features.Warehouses;

public record WarehouseDto(
    Guid Id,
    string Code,
    string Name,
    string? Address,
    bool IsActive,
    DateTime CreatedAt);