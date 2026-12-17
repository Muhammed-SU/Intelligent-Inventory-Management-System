using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Application.Features.Products;
using AkilliStok.Application.Features.Suppliers;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.ProductSuppliers;

public class ProductSupplierService
{
    private readonly IProductSupplierRepository _productSupplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductSupplierService(
        IProductSupplierRepository productSupplierRepository,
        IProductRepository productRepository,
        ISupplierRepository supplierRepository,
        IUnitOfWork unitOfWork)
    {
        _productSupplierRepository = productSupplierRepository;
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductSupplierDto>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);

        var links = await _productSupplierRepository.GetByProductIdAsync(productId, cancellationToken);
        return links.Select(link => ToDto(link, link.Supplier!.Name)).ToList();
    }

    public async Task<ProductSupplierDto> AddAsync(
        Guid productId,
        AddProductSupplierRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureProductExistsAsync(productId, cancellationToken);

        var supplier = await _supplierRepository.GetByIdAsync(request.SupplierId, cancellationToken)
            ?? throw new InvalidRequestException($"Supplier '{request.SupplierId}' does not exist.");

        if (await _productSupplierRepository.ExistsAsync(productId, supplier.Id, cancellationToken))
        {
            throw new ConflictException("This supplier is already linked to the product.");
        }

        if (request.IsPreferred &&
            await _productSupplierRepository.HasPreferredSupplierAsync(productId, cancellationToken))
        {
            throw new ConflictException("This product already has a preferred supplier.");
        }

        var link = new ProductSupplier(
            productId,
            supplier.Id,
            request.SupplierSku,
            request.UnitPrice,
            request.LeadTimeDays,
            request.MinOrderQuantity,
            request.IsPreferred);

        _productSupplierRepository.Add(link);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(link, supplier.Name);
    }

    private async Task EnsureProductExistsAsync(Guid productId, CancellationToken cancellationToken)
    {
        if (await _productRepository.GetByIdAsync(productId, cancellationToken) is null)
        {
            throw new NotFoundException($"Product '{productId}' was not found.");
        }
    }

    private static ProductSupplierDto ToDto(ProductSupplier link, string supplierName) => new(
        link.Id,
        link.ProductId,
        link.SupplierId,
        supplierName,
        link.SupplierSku,
        link.UnitPrice,
        link.LeadTimeDays,
        link.MinOrderQuantity,
        link.IsPreferred,
        link.CreatedAt);
}