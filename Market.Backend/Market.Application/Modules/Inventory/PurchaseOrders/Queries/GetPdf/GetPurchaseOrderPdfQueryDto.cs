namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf
{
    public class GetPurchaseOrderPdfQueryDto
    {
        public required string FileName { get; init; }
        public required byte[] Content { get; init; }
    }
}