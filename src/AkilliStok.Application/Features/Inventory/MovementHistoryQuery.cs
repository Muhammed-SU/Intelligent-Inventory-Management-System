using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Inventory;

public record MovementHistoryQuery
{
    public Guid? ProductId { get; init; }
    public Guid? WarehouseId { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}