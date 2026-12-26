using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItemEntity>
    {
        public void Configure(EntityTypeBuilder<GoodsReceiptItemEntity> builder)
        {
            builder.ToTable("GoodsReceiptItems");

            builder.HasOne(x => x.GoodsReceipt)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.GoodsReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PurchaseOrderItem)
                .WithMany()
                .HasForeignKey(x => x.PurchaseOrderItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}