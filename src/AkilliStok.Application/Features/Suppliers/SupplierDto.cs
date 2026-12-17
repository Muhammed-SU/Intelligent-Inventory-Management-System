namespace AkilliStok.Application.Features.Suppliers;

public record SupplierDto(
    Guid Id,
    string Name,
    string? TaxNumber,
    string? ContactName,
    string? Email,
    string? Phone,
    string? Address,
    bool IsActive,
    DateTime CreatedAt);