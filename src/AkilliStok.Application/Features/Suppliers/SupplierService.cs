using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Suppliers;

public class SupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SupplierService(ISupplierRepository supplierRepository, IUnitOfWork unitOfWork)
    {
        _supplierRepository = supplierRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SupplierDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var suppliers = await _supplierRepository.GetAllAsync(cancellationToken);
        return suppliers.Select(ToDto).ToList();
    }

    public async Task<SupplierDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id, cancellationToken);
        return supplier is null ? null : ToDto(supplier);
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = new Supplier(
            request.Name,
            request.TaxNumber,
            request.ContactName,
            request.Email,
            request.Phone,
            request.Address);

        if (supplier.TaxNumber is not null &&
            await _supplierRepository.TaxNumberExistsAsync(supplier.TaxNumber, cancellationToken))
        {
            throw new ConflictException($"A supplier with tax number '{supplier.TaxNumber}' already exists.");
        }

        _supplierRepository.Add(supplier);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(supplier);
    }

    private static SupplierDto ToDto(Supplier supplier) => new(
        supplier.Id,
        supplier.Name,
        supplier.TaxNumber,
        supplier.ContactName,
        supplier.Email,
        supplier.Phone,
        supplier.Address,
        supplier.IsActive,
        supplier.CreatedAt);
}