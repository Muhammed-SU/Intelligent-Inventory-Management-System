using AkilliStok.Application.Common.Security;
using Microsoft.AspNetCore.Authorization;
using AkilliStok.Application.Features.ProductSuppliers;
using Microsoft.AspNetCore.Mvc;

namespace AkilliStok.Api.Controllers;

[ApiController]
[Route("api/products/{productId:guid}/suppliers")]
public class ProductSuppliersController : ControllerBase
{
    private readonly ProductSupplierService _productSupplierService;

    public ProductSuppliersController(ProductSupplierService productSupplierService)
    {
        _productSupplierService = productSupplierService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductSupplierDto>>> GetAll(Guid productId, CancellationToken cancellationToken)
    {
        var links = await _productSupplierService.GetByProductIdAsync(productId, cancellationToken);
        return Ok(links);
    }

    [Authorize(Policy = Policies.CanManageMasterData)]
    [HttpPost]
    public async Task<ActionResult<ProductSupplierDto>> Add(
    Guid productId,
    AddProductSupplierRequest request,
    CancellationToken cancellationToken)
    {
        var link = await _productSupplierService.AddAsync(productId, request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { productId }, link);
    }
}