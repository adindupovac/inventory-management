namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.List
{
    public class ListPurchaseOrdersQuery : BasePagedQuery<ListPurchaseOrdersQueryDto>
    {
        public int? SupplierId { get; init; }
        public PurchaseOrderStatusType? Status { get; init; }
        public DateOnly? DateFrom { get; init; }
        public DateOnly? DateTo { get; init; }
    }
}