using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Warehouses;

public class WarehouseService
{
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WarehouseService(IWarehouseRepository warehouseRepository, IUnitOfWork unitOfWork)
    {
        _warehouseRepository = warehouseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var warehouses = await _warehouseRepository.GetAllAsync(cancellationToken);
        return warehouses.Select(ToDto).ToList();
    }

    public async Task<WarehouseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id, cancellationToken);
        return warehouse is null ? null : ToDto(warehouse);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse(request.Code, request.Name, request.Address);

        if (await _warehouseRepository.CodeExistsAsync(warehouse.Code, cancellationToken))
        {
            throw new ConflictException($"A warehouse with code '{warehouse.Code}' already exists.");
        }

        _warehouseRepository.Add(warehouse);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(warehouse);
    }

    private static WarehouseDto ToDto(Warehouse warehouse) => new(
        warehouse.Id,
        warehouse.Code,
        warehouse.Name,
        warehouse.Address,
        warehouse.IsActive,
        warehouse.CreatedAt);
}