namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.ListReceipts
{
    public class ListPurchaseOrderReceiptsQuery : IRequest<List<ListPurchaseOrderReceiptsQueryDto>>
    {
        public required int PurchaseOrderId { get; init; }
    }
}