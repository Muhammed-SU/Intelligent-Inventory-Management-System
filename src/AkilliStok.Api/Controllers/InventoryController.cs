using AkilliStok.Application.Common.Security;
using Microsoft.AspNetCore.Authorization;
using AkilliStok.Application.Common.Models;
using AkilliStok.Application.Features.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace AkilliStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;
    private readonly IInventoryQueries _inventoryQueries;

    public InventoryController(InventoryService inventoryService, IInventoryQueries inventoryQueries)
    {
        _inventoryService = inventoryService;
        _inventoryQueries = inventoryQueries;
    }

    [HttpGet("stock")]
    public async Task<ActionResult<List<StockLevelDto>>> GetStockLevels(
        [FromQuery] StockLevelQuery query,
        CancellationToken cancellationToken)
    {
        var stockLevels = await _inventoryQueries.GetStockLevelsAsync(query, cancellationToken);
        return Ok(stockLevels);
    }

    [HttpGet("movements")]
    public async Task<ActionResult<PagedResult<StockMovementHistoryDto>>> GetMovements(
        [FromQuery] MovementHistoryQuery query,
        CancellationToken cancellationToken)
    {
        var movements = await _inventoryQueries.GetMovementHistoryAsync(query, cancellationToken);
        return Ok(movements);
    }

    [Authorize(Policy = Policies.CanManageStock)]
    [HttpPost("receipts")]
    public async Task<ActionResult<StockMovementDto>> Receive(ReceiveStockRequest request, CancellationToken cancellationToken)
    {
        var movement = await _inventoryService.ReceiveAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, movement);
    }

    [Authorize(Policy = Policies.CanAdjustStock)]
    [HttpPost("adjustments")]
    public async Task<ActionResult<StockMovementDto>> Adjust(AdjustStockRequest request, CancellationToken cancellationToken)
    {
        var movement = await _inventoryService.AdjustAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, movement);
    }

    [Authorize(Policy = Policies.CanManageStock)]
    [HttpPost("transfers")]
    public async Task<ActionResult<TransferResultDto>> Transfer(TransferStockRequest request, CancellationToken cancellationToken)
    {
        var result = await _inventoryService.TransferAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }
}