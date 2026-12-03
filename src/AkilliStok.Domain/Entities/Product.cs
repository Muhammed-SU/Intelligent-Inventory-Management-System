using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliStok.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Sku { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public decimal CostPrice { get; private set; }
        public decimal SalePrice { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // EF Core uses this constructor when it loads products from the database.
        private Product() { }

        public Product(string sku, string name, string? description, decimal costPrice, decimal salePrice)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sku);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegative(costPrice);
            ArgumentOutOfRangeException.ThrowIfNegative(salePrice);

            Id = Guid.CreateVersion7();
            Sku = sku.Trim().ToUpperInvariant();
            Name = name.Trim();
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            CostPrice = costPrice;
            SalePrice = salePrice;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
