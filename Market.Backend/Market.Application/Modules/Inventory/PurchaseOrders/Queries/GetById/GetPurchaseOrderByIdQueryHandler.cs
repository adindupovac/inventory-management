namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById
{
    public class GetPurchaseOrderByIdQueryHandler(IAppDbContext db) : IRequestHandler<GetPurchaseOrderByIdQuery, GetPurchaseOrderByIdQueryDto>
    {
        public async Task<GetPurchaseOrderByIdQueryDto> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {
            return await db.PurchaseOrders
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new GetPurchaseOrderByIdQueryDto
                {
                    Id = x.Id,
                    ReferenceNumber = x.ReferenceNumber,
                    Status = x.Status,
                    SupplierId = x.SupplierId,
                    SupplierName = x.Supplier!.Name,
                    CreatedByUserName = x.CreatedByUser!.Firstname + " " + x.CreatedByUser.Lastname,
                    OrderedAtUtc = x.OrderedAtUtc,
                    ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                    CurrencyId = x.CurrencyId,
                    CurrencyCode = x.Currency!.Code,
                    ExchangeRateToBase = x.ExchangeRateToBase,
                    TotalAmount = x.TotalAmount,
                    TotalAmountBase = x.TotalAmountBase,
                    ClosedAtUtc = x.ClosedAtUtc,
                    CloseReason = x.CloseReason,
                    Note = x.Note,
                    Items = x.Items
                        .OrderBy(i => i.Id)
                        .Select(i => new GetPurchaseOrderByIdQueryDtoItem
                        {
                            Id = i.Id,
                            ProductId = i.ProductId,
                            ProductName = i.Product!.Name,
                            ProductSku = i.Product.Sku,
                            QuantityOrdered = i.QuantityOrdered,
                            QuantityReceived = i.QuantityReceived,
                            UnitPrice = i.UnitPrice,
                            LineTotal = i.LineTotal
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.Id}) nije pronađena.");
        }
    }
}