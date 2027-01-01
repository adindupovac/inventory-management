namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf
{
    public class GetPurchaseOrderPdfQuery : IRequest<GetPurchaseOrderPdfQueryDto>
    {
        public int Id { get; set; }
    }
}