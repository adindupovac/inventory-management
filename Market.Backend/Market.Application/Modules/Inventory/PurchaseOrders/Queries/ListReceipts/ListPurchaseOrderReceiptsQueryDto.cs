namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.ListReceipts
{
    public class ListPurchaseOrderReceiptsQueryDto
    {
        public required int Id { get; init; }
        public required string ReferenceNumber { get; init; }
        public required DateTime ReceivedAtUtc { get; init; }
        public required string ReceivedByUserName { get; init; }
        public string? DeliveryNoteNumber { get; init; }
        public string? Note { get; init; }
        public required List<ListPurchaseOrderReceiptsQueryDtoItem> Items { get; init; }
    }

    public class ListPurchaseOrderReceiptsQueryDtoItem
    {
        public required int Id { get; init; }
        public required int PurchaseOrderItemId { get; init; }
        public required int ProductId { get; init; }
        public required string ProductName { get; init; }
        public required string ProductSku { get; init; }
        public required int Quantity { get; init; }
    }
}