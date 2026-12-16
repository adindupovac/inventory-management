using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Common
{
    public static class SupplierProductPreferred
    {
        public static async Task ClearOthersAsync(IAppDbContext db, int productId, CancellationToken cancellationToken)
        {
            var preferred = await db.SupplierProducts
                .Where(x => x.ProductId == productId && x.IsPreferred)
                .ToListAsync(cancellationToken);

            foreach (var item in preferred)
                item.IsPreferred = false;
        }
    }
}