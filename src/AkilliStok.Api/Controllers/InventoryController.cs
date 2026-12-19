using AkilliStok.Application.Features.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace AkilliStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("receipts")]
    public async Task<ActionResult<StockMovementDto>> Receive(ReceiveStockRequest request, CancellationToken cancellationToken)
    {
        var movement = await _inventoryService.ReceiveAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, movement);
    }

    [HttpPost("adjustments")]
    public async Task<ActionResult<StockMovementDto>> Adjust(AdjustStockRequest request, CancellationToken cancellationToken)
    {
        var movement = await _inventoryService.AdjustAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, movement);
    }

    [HttpPost("transfers")]
    public async Task<ActionResult<TransferResultDto>> Transfer(TransferStockRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.TransferAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }
}