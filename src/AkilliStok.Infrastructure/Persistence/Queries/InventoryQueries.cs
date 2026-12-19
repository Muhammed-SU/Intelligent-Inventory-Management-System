using AkilliStok.Application.Common.Models;
using AkilliStok.Application.Features.Inventory;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Queries;

public class InventoryQueries : IInventoryQueries
{
    private readonly AppDbContext _context;

    public InventoryQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockLevelDto>> GetStockLevelsAsync(
        StockLevelQuery query,
        CancellationToken cancellationToken)
    {
        var items = _context.InventoryItems.AsNoTracking();

        if (query.ProductId is not null)
        {
            items = items.Where(i => i.ProductId == query.ProductId);
        }

        if (query.WarehouseId is not null)
        {
            items = items.Where(i => i.WarehouseId == query.WarehouseId);
        }

        return await items
            .OrderBy(i => i.Product!.Name)
            .ThenBy(i => i.Warehouse!.Code)
            .Select(i => new StockLevelDto(
                i.ProductId,
                i.Product!.Sku,
                i.Product.Name,
                i.WarehouseId,
                i.Warehouse!.Code,
                i.Warehouse.Name,
                i.QuantityOnHand,
                i.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<StockMovementHistoryDto>> GetMovementHistoryAsync(
        MovementHistoryQuery query,
        CancellationToken cancellationToken)
    {
        var movements = _context.StockMovements.AsNoTracking();

        if (query.ProductId is not null)
        {
            movements = movements.Where(m => m.ProductId == query.ProductId);
        }

        if (query.WarehouseId is not null)
        {
            movements = movements.Where(m => m.WarehouseId == query.WarehouseId);
        }

        var totalCount = await movements.CountAsync(cancellationToken);

        var items = await movements
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(m => new StockMovementHistoryDto(
                m.Id,
                m.CreatedAt,
                m.Type,
                m.ProductId,
                m.Product!.Sku,
                m.Product.Name,
                m.WarehouseId,
                m.Warehouse!.Code,
                m.Quantity,
                m.BalanceAfter,
                m.Note,
                m.ReferenceId))
            .ToListAsync(cancellationToken);

        return new PagedResult<StockMovementHistoryDto>(items, query.Page, query.PageSize, totalCount);
    }
}