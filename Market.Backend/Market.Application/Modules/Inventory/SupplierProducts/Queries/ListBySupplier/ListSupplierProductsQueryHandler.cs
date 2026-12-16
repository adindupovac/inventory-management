using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListBySupplier
{
    public class ListSupplierProductsQueryHandler(IAppDbContext db) : IRequestHandler<ListSupplierProductsQuery, PageResult<ListSupplierProductsQueryDto>>
    {
        public async Task<PageResult<ListSupplierProductsQueryDto>> Handle(ListSupplierProductsQuery request, CancellationToken cancellationToken)
        {
            if (!await db.Suppliers.AnyAsync(x => x.Id == request.SupplierId, cancellationToken))
                throw new MarketNotFoundException($"Dobavljač (ID={request.SupplierId}) nije pronađen.");

            var q = db.SupplierProducts.AsNoTracking().Where(x => x.SupplierId == request.SupplierId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                q = q.Where(x => x.Product!.Name.ToLower().Contains(search)
                    || x.Product!.Sku.ToLower().Contains(search)
                    || (x.SupplierSku != null && x.SupplierSku.ToLower().Contains(search)));
            }

            var projected = q.OrderBy(x => x.Product!.Name)
                .ThenBy(x => x.Id)
                .Select(x => new ListSupplierProductsQueryDto
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product!.Name,
                    ProductSku = x.Product!.Sku,
                    SupplierSku = x.SupplierSku,
                    PurchasePrice = x.PurchasePrice,
                    CurrencyId = x.CurrencyId,
                    CurrencyCode = x.Currency!.Code,
                    IsPreferred = x.IsPreferred,
                });

            return await PageResult<ListSupplierProductsQueryDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}