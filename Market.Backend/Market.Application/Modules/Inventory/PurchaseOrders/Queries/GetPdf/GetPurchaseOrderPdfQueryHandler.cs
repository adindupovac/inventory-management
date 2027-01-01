namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf
{
    public class GetPurchaseOrderPdfQueryHandler(IAppDbContext db, IPurchaseOrderPdfGenerator pdfGenerator)
        : IRequestHandler<GetPurchaseOrderPdfQuery, GetPurchaseOrderPdfQueryDto>
    {
        public async Task<GetPurchaseOrderPdfQueryDto> Handle(GetPurchaseOrderPdfQuery request, CancellationToken cancellationToken)
        {
            var company = await db.AppSettings
                .AsNoTracking()
                .Where(x => x.Id == AppSettingsEntity.SingletonId)
                .Select(x => new { x.CompanyName, x.CompanyAddress, x.CompanyTaxNumber })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException("Postavke aplikacije nisu pronađene.");

            var model = await db.PurchaseOrders
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new PurchaseOrderPdfModel
                {
                    CompanyName = company.CompanyName,
                    CompanyAddress = company.CompanyAddress,
                    CompanyTaxNumber = company.CompanyTaxNumber,
                    SupplierName = x.Supplier!.Name,
                    SupplierAddress = x.Supplier.Address,
                    SupplierCity = x.Supplier.City,
                    SupplierTaxNumber = x.Supplier.TaxNumber,
                    SupplierEmail = x.Supplier.Email,
                    ReferenceNumber = x.ReferenceNumber,
                    OrderedAtUtc = x.OrderedAtUtc,
                    ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                    CurrencyCode = x.Currency!.Code,
                    TotalAmount = x.TotalAmount,
                    Items = x.Items
                        .OrderBy(i => i.Id)
                        .Select(i => new PurchaseOrderPdfModelItem
                        {
                            ProductName = i.Product!.Name,
                            ProductSku = i.Product.Sku,
                            Quantity = i.QuantityOrdered,
                            UnitPrice = i.UnitPrice,
                            LineTotal = i.LineTotal,
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.Id}) nije pronađena.");

            return new GetPurchaseOrderPdfQueryDto
            {
                FileName = $"{model.ReferenceNumber}.pdf",
                Content = pdfGenerator.Generate(model)
            };
        }
    }
}