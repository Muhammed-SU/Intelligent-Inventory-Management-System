using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.ProductSuppliers;

public record AddProductSupplierRequest
{
    public Guid SupplierId { get; init; }

    [MaxLength(50)]
    public string? SupplierSku { get; init; }

    [Range(0.0, 1_000_000_000.0)]
    public decimal UnitPrice { get; init; }

    [Range(0, 365)]
    public int LeadTimeDays { get; init; }

    [Range(0.001, 1_000_000_000.0)]
    public decimal MinOrderQuantity { get; init; }

    public bool IsPreferred { get; init; }
}