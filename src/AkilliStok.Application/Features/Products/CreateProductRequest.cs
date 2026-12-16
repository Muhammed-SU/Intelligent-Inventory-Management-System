using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace AkilliStok.Application.Features.Products
{
    public class CreateProductRequest
    {
        [Required, MaxLength(50)]
        public string Sku { get; init; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; init; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; init; }

        [Range(0.0, 1_000_000_000.0)]
        public decimal CostPrice { get; init; }

        [Range(0.0, 1_000_000_000.0)]
        public decimal SalePrice { get; init; }

        public Guid CategoryId { get; init; }
    }
}
