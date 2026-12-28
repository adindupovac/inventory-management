using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;
using Market.Domain.Entities.Sales;

namespace Market.Domain.Entities.Inventory
{
    public class StockMovementEntity : BaseEntity
    {
        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }
        public StockMovementType Type { get; set; }
        public int QuantityChange { get; set; }
        public int QuantityAfter { get; set; }
        public DateTime OccurredAtUtc { get; set; }
        public int UserId { get; set; }
        public MarketUserEntity? User { get; set; }
        public int? GoodsReceiptItemId { get; set; }
        public GoodsReceiptItemEntity? GoodsReceiptItem { get; set; }
        public int? OrderItemId { get; set; }
        public OrderItemEntity? OrderItem { get; set; }
        public string? Reason { get; set; }

        public static class Constraints
        {
            public const int ReasonMaxLength = 500;
        }
    }
}