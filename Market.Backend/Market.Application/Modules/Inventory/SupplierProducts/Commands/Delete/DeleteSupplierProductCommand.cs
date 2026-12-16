using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Delete
{
    public class DeleteSupplierProductCommand : IRequest<Unit>
    {
        public required int SupplierId { get; set; }
        public required int Id { get; set; }
    }
}