using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.List
{
    public class ListSuppliersQuery : BasePagedQuery<ListSuppliersQueryDto>
    {
        public string? Search { get; init; }
        public string? City { get; init; }
        public bool? IsActive { get; init; }
    }
}