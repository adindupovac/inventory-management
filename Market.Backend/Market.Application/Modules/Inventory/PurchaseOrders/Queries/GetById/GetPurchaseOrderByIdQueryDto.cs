namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById
{
    public class GetPurchaseOrderByIdQueryDto
    {
        public required int Id { get; init; }
        public required string ReferenceNumber { get; init; }
        public required PurchaseOrderStatusType Status { get; init; }
        public required int SupplierId { get; init; }
        public required string SupplierName { get; init; }
        public required string CreatedByUserName { get; init; }
        public required DateTime OrderedAtUtc { get; init; }
        public DateTime? ExpectedDeliveryDate { get; init; }
        public required int CurrencyId { get; init; }
        public required string CurrencyCode { get; init; }
        public required decimal ExchangeRateToBase { get; init; }
        public required decimal TotalAmount { get; init; }
        public required decimal TotalAmountBase { get; init; }
        public DateTime? ClosedAtUtc { get; init; }
        public string? CloseReason { get; init; }
        public string? Note { get; init; }
        public required List<GetPurchaseOrderByIdQueryDtoItem> Items { get; init; }
    }

    public class GetPurchaseOrderByIdQueryDtoItem
    {
        public required int Id { get; init; }
        public required int ProductId { get; init; }
        public required string ProductName { get; init; }
        public required string ProductSku { get; init; }
        public required int QuantityOrdered { get; init; }
        public required int QuantityReceived { get; init; }
        public required decimal UnitPrice { get; init; }
        public required decimal LineTotal { get; init; }
    }
}