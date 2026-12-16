using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListBySupplier
{
    public class ListSupplierProductsQueryDto
    {
        public required int Id { get; init; }
        public required int ProductId { get; init; }
        public required string ProductName { get; init; }
        public required string ProductSku { get; init; }
        public string? SupplierSku { get; init; }
        public required decimal PurchasePrice { get; init; }
        public required int CurrencyId { get; init; }
        public required string CurrencyCode { get; init; }
        public required bool IsPreferred { get; init; }
    }
}