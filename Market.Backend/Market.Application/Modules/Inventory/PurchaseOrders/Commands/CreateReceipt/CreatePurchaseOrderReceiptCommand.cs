namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.CreateReceipt
{
    public class CreatePurchaseOrderReceiptCommand : IRequest<int>
    {
        [JsonIgnore]
        public int PurchaseOrderId { get; set; }

        public string? DeliveryNoteNumber { get; init; }
        public string? Note { get; init; }
        public List<CreatePurchaseOrderReceiptCommandItem> Items { get; init; } = [];
    }

    public class CreatePurchaseOrderReceiptCommandItem
    {
        public int PurchaseOrderItemId { get; init; }
        public int Quantity { get; init; }
    }
}