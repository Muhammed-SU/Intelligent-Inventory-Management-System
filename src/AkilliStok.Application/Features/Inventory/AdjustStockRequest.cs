using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Inventory;

public record AdjustStockRequest
{
    public Guid ProductId { get; init; }
    public Guid WarehouseId { get; init; }

    // Positive adds stock, negative removes it. For example, -3 for three damaged units.
    [Range(-1_000_000_000.0, 1_000_000_000.0)]
    public decimal QuantityChange { get; init; }

    [Required, MaxLength(500)]
    public string Reason { get; init; } = string.Empty;
}