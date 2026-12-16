namespace AkilliStok.Application.Features.Products
{
    public record ProductDto(
    Guid Id,
    string Sku,
    string Name,
    string? Description,
    decimal CostPrice,
    decimal SalePrice,
    bool IsActive,
    DateTime CreatedAt,
    Guid CategoryId,
    string CategoryName);
}
