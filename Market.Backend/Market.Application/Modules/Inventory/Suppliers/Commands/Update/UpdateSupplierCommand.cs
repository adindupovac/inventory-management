using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Update
{
    public class UpdateSupplierCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }

        public required string Name { get; init; }
        public string? ContactPerson { get; init; }
        public required string Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? City { get; init; }
        public string? TaxNumber { get; init; }
        public int DefaultCurrencyId { get; init; }
        public required bool IsActive { get; init; }
        public string? Note { get; init; }
    }
}