using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Application.Features.Categories;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Products;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(p => ToDto(p, p.Category!.Name)).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToDto(product, product.Category!.Name);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new InvalidRequestException($"Category '{request.CategoryId}' does not exist.");

        var product = new Product(
            request.Sku,
            request.Name,
            request.Description,
            request.CostPrice,
            request.SalePrice,
            category.Id);

        if (await _productRepository.SkuExistsAsync(product.Sku, cancellationToken))
        {
            throw new ConflictException($"A product with SKU '{product.Sku}' already exists.");
        }

        _productRepository.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(product, category.Name);
    }

    private static ProductDto ToDto(Product product, string categoryName) => new(
        product.Id,
        product.Sku,
        product.Name,
        product.Description,
        product.CostPrice,
        product.SalePrice,
        product.IsActive,
        product.CreatedAt,
        product.CategoryId,
        categoryName);
}