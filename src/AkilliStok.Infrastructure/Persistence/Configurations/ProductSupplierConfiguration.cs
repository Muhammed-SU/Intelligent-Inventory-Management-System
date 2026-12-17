using AkilliStok.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliStok.Infrastructure.Persistence.Configurations;

public class ProductSupplierConfiguration : IEntityTypeConfiguration<ProductSupplier>
{
    public void Configure(EntityTypeBuilder<ProductSupplier> builder)
    {
        builder.ToTable("ProductSuppliers");

        builder.HasKey(ps => ps.Id);
        builder.Property(ps => ps.Id)
            .ValueGeneratedNever();

        builder.Property(ps => ps.SupplierSku)
            .HasMaxLength(50);

        builder.Property(ps => ps.UnitPrice)
            .HasPrecision(18, 2);

        builder.Property(ps => ps.MinOrderQuantity)
            .HasPrecision(18, 3);

        // A supplier can be linked to the same product only once.
        builder.HasIndex(ps => new { ps.ProductId, ps.SupplierId })
            .IsUnique();

        // A product can have at most one preferred supplier.
        builder.HasIndex(ps => ps.ProductId, "IX_ProductSuppliers_ProductId_Preferred")
            .IsUnique()
            .HasFilter("\"IsPreferred\" = true");

        builder.HasOne(ps => ps.Product)
            .WithMany()
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Supplier)
            .WithMany()
            .HasForeignKey(ps => ps.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}