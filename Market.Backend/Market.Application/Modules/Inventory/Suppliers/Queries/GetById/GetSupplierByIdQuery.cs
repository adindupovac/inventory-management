using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.GetById
{
    public class GetSupplierByIdQuery : IRequest<GetSupplierByIdQueryDto>
    {
        public int Id { get; set; }
    }
}