using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovementEntity>
    {
        public void Configure(EntityTypeBuilder<StockMovementEntity> builder)
        {
            builder.ToTable("StockMovements");

            builder.Property(x => x.Reason)
                .HasMaxLength(StockMovementEntity.Constraints.ReasonMaxLength);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.GoodsReceiptItem)
                .WithMany()
                .HasForeignKey(x => x.GoodsReceiptItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.OrderItem)
                .WithMany()
                .HasForeignKey(x => x.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}