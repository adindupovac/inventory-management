namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Close
{
    public class ClosePurchaseOrderCommand : IRequest
    {
        [JsonIgnore]
        public int Id { get; set; }

        public string Reason { get; init; } = string.Empty;
    }
}