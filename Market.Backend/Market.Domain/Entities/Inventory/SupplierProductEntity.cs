using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Inventory
{
    public class SupplierProductEntity : BaseEntity
    {
        public int SupplierId { get; set; }
        public SupplierEntity? Supplier { get; set; }
        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }
        public string? SupplierSku { get; set; }
        public decimal PurchasePrice { get; set; }
        public int CurrencyId { get; set; }
        public CurrencyEntity? Currency { get; set; }
        public bool IsPreferred { get; set; }

        public static class Constraints
        {
            public const int SupplierSkuMaxLength = 50;
        }
    }
}