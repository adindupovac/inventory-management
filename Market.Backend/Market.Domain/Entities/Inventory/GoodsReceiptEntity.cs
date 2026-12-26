using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Inventory
{
    public class GoodsReceiptEntity : BaseEntity
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public int PurchaseOrderId { get; set; }
        public PurchaseOrderEntity? PurchaseOrder { get; set; }
        public DateTime ReceivedAtUtc { get; set; }
        public int ReceivedByUserId { get; set; }
        public MarketUserEntity? ReceivedByUser { get; set; }
        public string? DeliveryNoteNumber { get; set; }
        public string? Note { get; set; }
        public IReadOnlyCollection<GoodsReceiptItemEntity> Items { get; set; } = new List<GoodsReceiptItemEntity>();

        public static class Constraints
        {
            public const int ReferenceNumberMaxLength = 30;
            public const int DeliveryNoteNumberMaxLength = 50;
            public const int NoteMaxLength = 1000;
        }
    }
}