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
        await EnsureProductExistsAsync(request.ProductId, cancellationToken);
        await EnsureWarehouseExistsAsync(request.WarehouseId, cancellationToken);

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

        await EnsureProductExistsAsync(request.ProductId, cancellationToken);
        await EnsureWarehouseExistsAsync(request.WarehouseId, cancellationToken);

        var item = await GetOrCreateItemAsync(request.ProductId, request.WarehouseId, cancellationToken);

        var movement = request.QuantityChange > 0
            ? item.AddStock(StockMovementType.AdjustmentIn, request.QuantityChange, request.Reason)
            : item.RemoveStock(StockMovementType.AdjustmentOut, -request.QuantityChange, request.Reason);

        _inventoryRepository.AddMovement(movement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(movement);
    }

    public async Task<TransferResultDto> TransferAsync(TransferStockRequest request, CancellationToken cancellationToken)
    {
        if (request.FromWarehouseId == request.ToWarehouseId)
        {
            throw new InvalidRequestException("Source and destination warehouses must be different.");
        }

        await EnsureProductExistsAsync(request.ProductId, cancellationToken);
        await EnsureWarehouseExistsAsync(request.FromWarehouseId, cancellationToken);
        await EnsureWarehouseExistsAsync(request.ToWarehouseId, cancellationToken);

        var source = await GetOrCreateItemAsync(request.ProductId, request.FromWarehouseId, cancellationToken);
        var destination = await GetOrCreateItemAsync(request.ProductId, request.ToWarehouseId, cancellationToken);

        var transferId = Guid.CreateVersion7();

        var outgoing = source.RemoveStock(StockMovementType.TransferOut, request.Quantity, request.Note, transferId);
        var incoming = destination.AddStock(StockMovementType.TransferIn, request.Quantity, request.Note, transferId);

        _inventoryRepository.AddMovement(outgoing);
        _inventoryRepository.AddMovement(incoming);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransferResultDto(transferId, ToDto(outgoing), ToDto(incoming));
    }

    private async Task EnsureProductExistsAsync(Guid productId, CancellationToken cancellationToken)
    {
        if (await _productRepository.GetByIdAsync(productId, cancellationToken) is null)
        {
            throw new InvalidRequestException($"Product '{productId}' does not exist.");
        }
    }

    private async Task EnsureWarehouseExistsAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        if (await _warehouseRepository.GetByIdAsync(warehouseId, cancellationToken) is null)
        {
            throw new InvalidRequestException($"Warehouse '{warehouseId}' does not exist.");
        }
    }

    private async Task<InventoryItem> GetOrCreateItemAsync(
        Guid productId,
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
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
        movement.ReferenceId,
        movement.CreatedAt);
}