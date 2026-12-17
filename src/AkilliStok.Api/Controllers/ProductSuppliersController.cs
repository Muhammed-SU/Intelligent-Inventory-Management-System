using AkilliStok.Application.Common.Exceptions;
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
        try
        {
            var links = await _productSupplierService.GetByProductIdAsync(productId, cancellationToken);
            return Ok(links);
        }
        catch (NotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Product not found", detail: ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProductSupplierDto>> Add(
        Guid productId,
        AddProductSupplierRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var link = await _productSupplierService.AddAsync(productId, request, cancellationToken);
            return CreatedAtAction(nameof(GetAll), new { productId }, link);
        }
        catch (NotFoundException ex)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Product not found", detail: ex.Message);
        }
        catch (InvalidRequestException ex)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid request", detail: ex.Message);
        }
        catch (ConflictException ex)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: ex.Message);
        }
    }
}