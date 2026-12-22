namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.List
{
    public class ListPurchaseOrdersQueryHandler(IAppDbContext db) : IRequestHandler<ListPurchaseOrdersQuery, PageResult<ListPurchaseOrdersQueryDto>>
    {
        public async Task<PageResult<ListPurchaseOrdersQueryDto>> Handle(ListPurchaseOrdersQuery request, CancellationToken cancellationToken)
        {
            var q = db.PurchaseOrders.AsNoTracking();

            if (request.SupplierId is not null)
                q = q.Where(x => x.SupplierId == request.SupplierId);

            if (request.Status is not null)
                q = q.Where(x => x.Status == request.Status);

            if (request.DateFrom is not null)
            {
                var from = request.DateFrom.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                q = q.Where(x => x.OrderedAtUtc >= from);
            }

            if (request.DateTo is not null)
            {
                var nextDay = request.DateTo.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                q = q.Where(x => x.OrderedAtUtc < nextDay);
            }

            var projected = q
                .OrderByDescending(x => x.OrderedAtUtc)
                .ThenByDescending(x => x.Id)
                .Select(x => new ListPurchaseOrdersQueryDto
                {
                    Id = x.Id,
                    ReferenceNumber = x.ReferenceNumber,
                    SupplierId = x.SupplierId,
                    SupplierName = x.Supplier!.Name,
                    Status = x.Status,
                    OrderedAtUtc = x.OrderedAtUtc,
                    ExpectedDeliveryDate = x.ExpectedDeliveryDate,
                    CurrencyCode = x.Currency!.Code,
                    TotalAmount = x.TotalAmount,
                    TotalAmountBase = x.TotalAmountBase
                });

            return await PageResult<ListPurchaseOrdersQueryDto>
                .FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}