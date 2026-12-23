namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Send
{
    public class SendPurchaseOrderCommand : IRequest
    {
        public int Id { get; init; }
    }
}