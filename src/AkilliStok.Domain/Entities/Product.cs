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
        public Guid CategoryId { get; private set; }
        public Category? Category { get; private set; }

        // EF Core uses this constructor when it loads products from the database.
        private Product() { }

        public Product(string sku, string name, string? description, decimal costPrice, decimal salePrice, Guid categoryId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sku);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegative(costPrice);
            ArgumentOutOfRangeException.ThrowIfNegative(salePrice);

            if (categoryId == Guid.Empty)
            {
                throw new ArgumentException("A product must belong to a category.", nameof(categoryId));
            }

            Id = Guid.CreateVersion7();
            Sku = sku.Trim().ToUpperInvariant();
            Name = name.Trim();
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            CostPrice = costPrice;
            SalePrice = salePrice;
            CategoryId = categoryId;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
