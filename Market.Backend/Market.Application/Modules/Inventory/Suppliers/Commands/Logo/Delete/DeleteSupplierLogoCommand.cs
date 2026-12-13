using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Delete
{
    public class DeleteSupplierLogoCommand : IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}