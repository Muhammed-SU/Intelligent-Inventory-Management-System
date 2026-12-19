using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Inventory;

public record TransferStockRequest
{
    public Guid ProductId { get; init; }
    public Guid FromWarehouseId { get; init; }
    public Guid ToWarehouseId { get; init; }

    [Range(0.001, 1_000_000_000.0)]
    public decimal Quantity { get; init; }

    [MaxLength(500)]
    public string? Note { get; init; }
}