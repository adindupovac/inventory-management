using Market.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.GetById
{
    public class GetSupplierByIdQueryDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public string? ContactPerson { get; init; }
        public required string Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? City { get; init; }
        public string? TaxNumber { get; init; }
        public required int DefaultCurrencyId { get; init; }
        public required string DefaultCurrencyCode { get; init; }
        public required bool IsActive { get; init; }
        public string? Note { get; init; }
        public string? LogoUrl { get; init; }
    }
}