using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrderEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderEntity> builder)
        {
            builder.ToTable("PurchaseOrders");

            builder.Property(x => x.ReferenceNumber)
               .IsRequired()
               .HasMaxLength(PurchaseOrderEntity.Constraints.ReferenceNumberMaxLength);

            builder.Property(x => x.CloseReason)
                .HasMaxLength(PurchaseOrderEntity.Constraints.CloseReasonMaxLength);

            builder.Property(x => x.Note)
                .HasMaxLength(PurchaseOrderEntity.Constraints.NoteMaxLength);

            builder.Property(x => x.ExchangeRateToBase)
                .HasPrecision(ExchangeRateEntity.Constraints.RatePrecision, ExchangeRateEntity.Constraints.RateScale);

            builder.HasIndex(x => x.ReferenceNumber)
                .IsUnique();

            builder.HasOne(x => x.Supplier)
                .WithMany()
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}