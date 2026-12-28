namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.ListReceipts
{
    public class ListPurchaseOrderReceiptsQueryHandler(IAppDbContext db) : IRequestHandler<ListPurchaseOrderReceiptsQuery, List<ListPurchaseOrderReceiptsQueryDto>>
    {
        public async Task<List<ListPurchaseOrderReceiptsQueryDto>> Handle(ListPurchaseOrderReceiptsQuery request, CancellationToken cancellationToken)
        {
            if (!await db.PurchaseOrders.AnyAsync(x => x.Id == request.PurchaseOrderId, cancellationToken))
                throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.PurchaseOrderId}) nije pronađena.");

            return await db.GoodsReceipts
                .AsNoTracking()
                .Where(x => x.PurchaseOrderId == request.PurchaseOrderId)
                .OrderByDescending(x => x.ReceivedAtUtc)
                .ThenByDescending(x => x.Id)
                .Select(x => new ListPurchaseOrderReceiptsQueryDto
                {
                    Id = x.Id,
                    ReferenceNumber = x.ReferenceNumber,
                    ReceivedAtUtc = x.ReceivedAtUtc,
                    ReceivedByUserName = x.ReceivedByUser!.Firstname + " " + x.ReceivedByUser.Lastname,
                    DeliveryNoteNumber = x.DeliveryNoteNumber,
                    Note = x.Note,
                    Items = x.Items
                        .OrderBy(i => i.Id)
                        .Select(i => new ListPurchaseOrderReceiptsQueryDtoItem
                        {
                            Id = i.Id,
                            PurchaseOrderItemId = i.PurchaseOrderItemId,
                            ProductId = i.PurchaseOrderItem!.ProductId,
                            ProductName = i.PurchaseOrderItem.Product!.Name,
                            ProductSku = i.PurchaseOrderItem!.Product.Sku,
                            Quantity = i.Quantity
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
        }
    }
}