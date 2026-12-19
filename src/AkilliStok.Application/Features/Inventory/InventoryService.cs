using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Application.Features.Products;
using AkilliStok.Application.Features.Warehouses;
using AkilliStok.Domain.Entities;
using AkilliStok.Domain.Enums;

namespace AkilliStok.Application.Features.Inventory;

public class InventoryService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IProductRepository _productRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(
        IInventoryRepository inventoryRepository,
        IProductRepository productRepository,
        IWarehouseRepository warehouseRepository,
        IUnitOfWork unitOfWork)
    {
        _inventoryRepository = inventoryRepository;
        _productRepository = productRepository;
        _warehouseRepository = warehouseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockMovementDto> ReceiveAsync(ReceiveStockRequest request, CancellationToken cancellationToken)
    {
        var item = await GetOrCreateItemAsync(request.ProductId, request.WarehouseId, cancellationToken);

        var movement = item.AddStock(StockMovementType.Receipt, request.Quantity, request.Note);

        _inventoryRepository.AddMovement(movement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(movement);
    }

    public async Task<StockMovementDto> AdjustAsync(AdjustStockRequest request, CancellationToken cancellationToken)
    {
        if (request.QuantityChange == 0)
        {
            throw new InvalidRequestException("Quantity change cannot be zero.");
        }

        var item = await GetOrCreateItemAsync(request.ProductId, request.WarehouseId, cancellationToken);

        var movement = request.QuantityChange > 0
            ? item.AddStock(StockMovementType.AdjustmentIn, request.QuantityChange, request.Reason)
            : item.RemoveStock(StockMovementType.AdjustmentOut, -request.QuantityChange, request.Reason);

        _inventoryRepository.AddMovement(movement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(movement);
    }

    private async Task<InventoryItem> GetOrCreateItemAsync(
        Guid productId,
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (await _productRepository.GetByIdAsync(productId, cancellationToken) is null)
        {
            throw new InvalidRequestException($"Product '{productId}' does not exist.");
        }

        if (await _warehouseRepository.GetByIdAsync(warehouseId, cancellationToken) is null)
        {
            throw new InvalidRequestException($"Warehouse '{warehouseId}' does not exist.");
        }

        var item = await _inventoryRepository.GetItemAsync(productId, warehouseId, cancellationToken);

        if (item is null)
        {
            item = new InventoryItem(productId, warehouseId);
            _inventoryRepository.AddItem(item);
        }

        return item;
    }

    private static StockMovementDto ToDto(StockMovement movement) => new(
        movement.Id,
        movement.ProductId,
        movement.WarehouseId,
        movement.Type,
        movement.Quantity,
        movement.BalanceAfter,
        movement.Note,
        movement.CreatedAt);
}