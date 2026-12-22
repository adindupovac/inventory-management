using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Inventory
{
    public class PurchaseOrderEntity : BaseEntity
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public SupplierEntity? Supplier { get; set; }
        public PurchaseOrderStatusType Status { get; set; } = PurchaseOrderStatusType.Draft;
        public int CreatedByUserId { get; set; }
        public MarketUserEntity? CreatedByUser { get; set; }
        public DateTime OrderedAtUtc { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public int CurrencyId { get; set; }
        public CurrencyEntity? Currency { get; set; }
        public decimal ExchangeRateToBase { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalAmountBase { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
        public string? CloseReason { get; set; }
        public string? Note { get; set; }
        public IReadOnlyCollection<PurchaseOrderItemEntity> Items { get; set; } = new List<PurchaseOrderItemEntity>();

        public static class Constraints
        {
            public const int ReferenceNumberMaxLength = 30;
            public const int CloseReasonMaxLength = 500;
            public const int NoteMaxLength = 1000;
        }
    }
}