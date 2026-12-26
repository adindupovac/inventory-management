using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceiptEntity>
    {
        public void Configure(EntityTypeBuilder<GoodsReceiptEntity> builder)
        {
            builder.ToTable("GoodsReceipts");

            builder.Property(x => x.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(GoodsReceiptEntity.Constraints.ReferenceNumberMaxLength);

            builder.Property(x => x.DeliveryNoteNumber)
                .HasMaxLength(GoodsReceiptEntity.Constraints.DeliveryNoteNumberMaxLength);

            builder.Property(x => x.Note)
                .HasMaxLength(GoodsReceiptEntity.Constraints.NoteMaxLength);

            builder.HasIndex(x => x.ReferenceNumber)
                .IsUnique();

            builder.HasOne(x => x.PurchaseOrder)
                .WithMany()
                .HasForeignKey(x => x.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReceivedByUser)
                .WithMany()
                .HasForeignKey(x => x.ReceivedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}