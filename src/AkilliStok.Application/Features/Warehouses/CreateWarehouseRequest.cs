using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Warehouses;

public record CreateWarehouseRequest
{
    [Required, MaxLength(20)]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "Code may contain only letters, digits and hyphens.")]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Address { get; init; }
}