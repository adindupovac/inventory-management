using Market.Domain.Common;

namespace Market.Domain.Entities.Inventory
{
    public class GoodsReceiptItemEntity : BaseEntity
    {
        public int GoodsReceiptId { get; set; }
        public GoodsReceiptEntity? GoodsReceipt { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public PurchaseOrderItemEntity? PurchaseOrderItem { get; set; }
        public int Quantity { get; set; }
    }
}