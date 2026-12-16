using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Update
{
    public class UpdateSupplierProductCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int SupplierId { get; set; }

        [JsonIgnore]
        public int Id { get; set; }

        public string? SupplierSku { get; init; }
        public decimal PurchasePrice { get; init; }
        public int CurrencyId { get; init; }
        public bool IsPreferred { get; init; }
    }
}