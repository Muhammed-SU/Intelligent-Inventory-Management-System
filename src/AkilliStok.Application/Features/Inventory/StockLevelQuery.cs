namespace AkilliStok.Application.Features.Inventory;

public record StockLevelQuery
{
    public Guid? ProductId { get; init; }
    public Guid? WarehouseId { get; init; }
}