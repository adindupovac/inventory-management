using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListByProduct
{
    public class ListProductSuppliersQueryHandler(IAppDbContext db) : IRequestHandler<ListProductSuppliersQuery, List<ListProductSuppliersQueryDto>>
    {
        public async Task<List<ListProductSuppliersQueryDto>> Handle(ListProductSuppliersQuery request, CancellationToken cancellationToken)
        {
            if (!await db.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
                throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

            return await db.SupplierProducts.AsNoTracking()
                .Where(x => x.ProductId == request.ProductId && !x.Supplier!.IsDeleted)
                .OrderByDescending(x => x.IsPreferred)
                .ThenBy(x => x.Supplier!.Name)
                .Select(x => new ListProductSuppliersQueryDto
                {
                    Id = x.Id,
                    SupplierId = x.SupplierId,
                    SupplierName = x.Supplier!.Name,
                    SupplierIsActive = x.Supplier!.IsActive,
                    SupplierSku = x.SupplierSku,
                    PurchasePrice = x.PurchasePrice,
                    CurrencyCode = x.Currency!.Code,
                    IsPreferred = x.IsPreferred,
                }).ToListAsync(cancellationToken);
        }
    }
}