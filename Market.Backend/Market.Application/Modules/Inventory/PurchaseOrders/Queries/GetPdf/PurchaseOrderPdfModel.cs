namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf
{
    /// <summary>
    /// Everything that is printed on the PDF of a purchase order.
    /// </summary>
    public class PurchaseOrderPdfModel
    {
        public required string CompanyName { get; init; }
        public string? CompanyAddress { get; init; }
        public string? CompanyTaxNumber { get; init; }

        public required string SupplierName { get; init; }
        public string? SupplierAddress { get; init; }
        public string? SupplierCity { get; init; }
        public string? SupplierTaxNumber { get; init; }
        public required string SupplierEmail { get; init; }

        public required string ReferenceNumber { get; init; }
        public required DateTime OrderedAtUtc { get; init; }
        public DateTime? ExpectedDeliveryDate { get; init; }

        public required string CurrencyCode { get; init; }
        public required decimal TotalAmount { get; init; }

        public required List<PurchaseOrderPdfModelItem> Items { get; init; }
    }

    public class PurchaseOrderPdfModelItem
    {
        public required string ProductName { get; init; }
        public required string ProductSku { get; init; }
        public required int Quantity { get; init; }
        public required decimal UnitPrice { get; init; }
        public required decimal LineTotal { get; init; }
    }
}