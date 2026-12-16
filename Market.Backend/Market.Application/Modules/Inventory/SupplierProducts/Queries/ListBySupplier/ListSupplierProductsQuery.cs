using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListBySupplier
{
    public class ListSupplierProductsQuery : BasePagedQuery<ListSupplierProductsQueryDto>
    {
        public required int SupplierId { get; set; }
        public string? Search { get; set; }
    }
}