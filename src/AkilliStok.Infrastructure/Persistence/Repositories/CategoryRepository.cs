using AkilliStok.Application.Features.Categories;
using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken) =>
        _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLowerInvariant();

        return _context.Categories
            .AnyAsync(c => c.Name.ToLower() == normalizedName, cancellationToken);
    }

    public void Add(Category category) => _context.Categories.Add(category);
}