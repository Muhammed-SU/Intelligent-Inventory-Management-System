namespace AkilliStok.Application.Features.ProductSuppliers;

public record ProductSupplierDto(
    Guid Id,
    Guid ProductId,
    Guid SupplierId,
    string SupplierName,
    string? SupplierSku,
    decimal UnitPrice,
    int LeadTimeDays,
    decimal MinOrderQuantity,
    bool IsPreferred,
    DateTime CreatedAt);