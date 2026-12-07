using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Delete
{
    public class DeleteSupplierCommand : IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}