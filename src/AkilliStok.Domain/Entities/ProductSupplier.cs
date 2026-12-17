using AkilliStok.Domain.Common;

namespace AkilliStok.Domain.Entities;

public class ProductSupplier : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }

    public Guid SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    public string? SupplierSku { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int LeadTimeDays { get; private set; }
    public decimal MinOrderQuantity { get; private set; }
    public bool IsPreferred { get; private set; }

    private ProductSupplier() { }

    public ProductSupplier(
        Guid productId,
        Guid supplierId,
        string? supplierSku,
        decimal unitPrice,
        int leadTimeDays,
        decimal minOrderQuantity,
        bool isPreferred)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("A product is required.", nameof(productId));
        }

        if (supplierId == Guid.Empty)
        {
            throw new ArgumentException("A supplier is required.", nameof(supplierId));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        ArgumentOutOfRangeException.ThrowIfNegative(leadTimeDays);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minOrderQuantity);

        ProductId = productId;
        SupplierId = supplierId;
        SupplierSku = string.IsNullOrWhiteSpace(supplierSku) ? null : supplierSku.Trim();
        UnitPrice = unitPrice;
        LeadTimeDays = leadTimeDays;
        MinOrderQuantity = minOrderQuantity;
        IsPreferred = isPreferred;
    }
}