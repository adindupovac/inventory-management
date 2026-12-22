namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Create
{
    public class CreatePurchaseOrderCommand : IRequest<int>
    {
        public int SupplierId { get; init; }
        public int CurrencyId { get; init; }
        public DateTime? ExpectedDeliveryDate { get; init; }
        public string? Note { get; init; }
        public List<CreatePurchaseOrderCommandItem> Items { get; init; } = [];
    }

    public class CreatePurchaseOrderCommandItem
    {
        public int ProductId { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
    }
}