using AkilliStok.Application.Common.Models;

namespace AkilliStok.Application.Features.Inventory;

public interface IInventoryQueries
{
    Task<List<StockLevelDto>> GetStockLevelsAsync(StockLevelQuery query, CancellationToken cancellationToken);

    Task<PagedResult<StockMovementHistoryDto>> GetMovementHistoryAsync(
        MovementHistoryQuery query,
        CancellationToken cancellationToken);
}