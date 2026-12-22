using Market.Domain.Entities.Inventory;

namespace Market.Infrastructure.Database.Configurations.Inventory
{
    public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItemEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderItemEntity> builder)
        {
            builder.ToTable("PurchaseOrderItems");

            builder.HasOne(x => x.PurchaseOrder)
               .WithMany(x => x.Items)
               .HasForeignKey(x => x.PurchaseOrderId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}