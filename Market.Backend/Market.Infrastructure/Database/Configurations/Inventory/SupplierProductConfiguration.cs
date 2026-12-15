using Market.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class SupplierProductConfiguration : IEntityTypeConfiguration<SupplierProductEntity>
    {
        public void Configure(EntityTypeBuilder<SupplierProductEntity> builder)
        {
            builder.ToTable("SupplierProducts");

            builder.Property(x => x.SupplierSku)
                .HasMaxLength(SupplierProductEntity.Constraints.SupplierSkuMaxLength);

            builder.Property(x => x.PurchasePrice)
                .HasPrecision(18, 2);

            builder.HasIndex(x => new { x.SupplierId, x.ProductId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasOne(x => x.Supplier)
                .WithMany()
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}