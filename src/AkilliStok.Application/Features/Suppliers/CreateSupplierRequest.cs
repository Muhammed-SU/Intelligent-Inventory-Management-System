using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Suppliers;

public record CreateSupplierRequest
{
    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Tax number must be 10 or 11 digits.")]
    public string? TaxNumber { get; init; }

    [MaxLength(100)]
    public string? ContactName { get; init; }

    [EmailAddress, MaxLength(254)]
    public string? Email { get; init; }

    [MaxLength(20)]
    public string? Phone { get; init; }

    [MaxLength(500)]
    public string? Address { get; init; }
}