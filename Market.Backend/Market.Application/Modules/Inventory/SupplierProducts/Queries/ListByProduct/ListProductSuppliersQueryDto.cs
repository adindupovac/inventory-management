using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Queries.ListByProduct
{
    public class ListProductSuppliersQueryDto
    {
        public required int Id { get; init; }
        public required int SupplierId { get; init; }
        public required string SupplierName { get; init; }
        public required bool SupplierIsActive { get; init; }
        public string? SupplierSku { get; init; }
        public required decimal PurchasePrice { get; init; }
        public required string CurrencyCode { get; init; }
        public required bool IsPreferred { get; init; }
    }
}