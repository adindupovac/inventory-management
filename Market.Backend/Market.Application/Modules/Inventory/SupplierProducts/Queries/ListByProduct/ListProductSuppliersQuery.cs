using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListByProduct
{
    public class ListProductSuppliersQuery : IRequest<List<ListProductSuppliersQueryDto>>
    {
        public required int ProductId { get; init; }
    }
}