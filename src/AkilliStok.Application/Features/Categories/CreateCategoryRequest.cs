using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Categories;

public record CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; init; }
}