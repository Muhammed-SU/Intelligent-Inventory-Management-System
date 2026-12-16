namespace AkilliStok.Application.Features.Categories;

public record CategoryDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt);