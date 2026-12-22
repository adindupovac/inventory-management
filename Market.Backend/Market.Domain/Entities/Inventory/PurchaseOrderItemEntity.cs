using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Inventory
{
    public class PurchaseOrderItemEntity : BaseEntity
    {
        public int PurchaseOrderId { get; set; }
        public PurchaseOrderEntity? PurchaseOrder { get; set; }
        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }
        public int QuantityOrdered { get; set; }
        public int QuantityReceived { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}