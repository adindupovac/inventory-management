using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Create
{
    public class CreateSupplierProductCommand : IRequest<int>
    {
        [JsonIgnore]
        public int SupplierId { get; set; }

        public int ProductId { get; init; }
        public string? SupplierSku { get; init; }
        public decimal PurchasePrice { get; init; }
        public int CurrencyId { get; init; }
        public bool IsPreferred { get; init; }
    }
}