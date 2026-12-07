using Market.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Create
{
    public class CreateSupplierCommand : IRequest<int>
    {
        public required string Name { get; set; }
        public string? ContactPerson { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? TaxNumber { get; set; }
        public int DefaultCurrencyId { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Note { get; set; }
    }
}