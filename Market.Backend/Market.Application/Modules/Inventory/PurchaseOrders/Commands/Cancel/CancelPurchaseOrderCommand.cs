namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Cancel
{
    public class CancelPurchaseOrderCommand : IRequest
    {
        public int Id { get; init; }
    }
}