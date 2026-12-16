using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Products
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            return products.Select(ToDto).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            return product is null ? null : ToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            var product = new Product(
                request.Sku,
                request.Name,
                request.Description,
                request.CostPrice,
                request.SalePrice,
                request.CategoryId);

            if (await _productRepository.SkuExistsAsync(product.Sku, cancellationToken))
            {
                throw new ConflictException($"A product with SKU '{product.Sku}' already exists.");
            }

            _productRepository.Add(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ToDto(product);
        }

        private static ProductDto ToDto(Product product) => new(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.CostPrice,
            product.SalePrice,
            product.IsActive,
            product.CreatedAt,
            product.CategoryId);
    }


}
