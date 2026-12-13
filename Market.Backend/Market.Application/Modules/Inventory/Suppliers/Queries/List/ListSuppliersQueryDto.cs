using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.List
{
    public class ListSuppliersQueryDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public string? ContactPerson { get; init; }
        public required string Email { get; init; }
        public string? Phone { get; init; }
        public string? City { get; init; }
        public required string DefaultCurrencyCode { get; init; }
        public required bool IsActive { get; init; }
        public string? LogoUrl { get; init; }
    }
}