namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.List
{
    public class ListPurchaseOrdersQueryDto
    {
        public required int Id { get; init; }
        public required string ReferenceNumber { get; init; }
        public required int SupplierId { get; init; }
        public required string SupplierName { get; init; }
        public required PurchaseOrderStatusType Status { get; init; }
        public required DateTime OrderedAtUtc { get; init; }
        public DateTime? ExpectedDeliveryDate { get; init; }
        public required string CurrencyCode { get; init; }
        public required decimal TotalAmount { get; init; }
        public required decimal TotalAmountBase { get; init; }
    }
}