using Market.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class SupplierConfiguration : IEntityTypeConfiguration<SupplierEntity>
    {
        public void Configure(EntityTypeBuilder<SupplierEntity> builder)
        {
            builder.ToTable("Suppliers");

            builder.Property(x => x.Name).IsRequired().HasMaxLength(SupplierEntity.Constraints.NameMaxLength);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(SupplierEntity.Constraints.EmailMaxLength);
            builder.Property(x => x.ContactPerson).HasMaxLength(SupplierEntity.Constraints.ContactPersonMaxLength);
            builder.Property(x => x.Phone).HasMaxLength(SupplierEntity.Constraints.PhoneMaxLength);
            builder.Property(x => x.Address).HasMaxLength(SupplierEntity.Constraints.AddressMaxLength);
            builder.Property(x => x.City).HasMaxLength(SupplierEntity.Constraints.CityMaxLength);
            builder.Property(x => x.TaxNumber).HasMaxLength(SupplierEntity.Constraints.TaxNumberMaxLength);
            builder.Property(x => x.Note).HasMaxLength(SupplierEntity.Constraints.NoteMaxLength);

            builder.HasIndex(x => x.TaxNumber).IsUnique().HasFilter("[IsDeleted] = 0 AND [TaxNumber] IS NOT NULL");

            builder.HasOne(x => x.DefaultCurrency).WithMany().HasForeignKey(x => x.DefaultCurrencyId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.LogoUrl).HasMaxLength(SupplierEntity.Constraints.LogoUrlMaxLength);
        }
    }
}