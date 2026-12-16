using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Interfaces;
using AkilliStok.Domain.Entities;

namespace AkilliStok.Application.Features.Categories;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(ToDto).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        return category is null ? null : ToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = new Category(request.Name, request.Description);

        if (await _categoryRepository.NameExistsAsync(category.Name, cancellationToken))
        {
            throw new ConflictException($"A category named '{category.Name}' already exists.");
        }

        _categoryRepository.Add(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(category);
    }

    private static CategoryDto ToDto(Category category) => new(
        category.Id,
        category.Name,
        category.Description,
        category.CreatedAt);
}