using Market.Application.Modules.Inventory.SupplierProducts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Update
{
    public class UpdateSupplierProductCommandHandler(IAppDbContext db) : IRequestHandler<UpdateSupplierProductCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateSupplierProductCommand request, CancellationToken cancellationToken)
        {
            if (!await db.Suppliers.AnyAsync(x => x.Id == request.SupplierId, cancellationToken))
                throw new MarketNotFoundException($"Dobavljač (ID={request.SupplierId}) nije pronađen.");

            var supplierProduct = await db.SupplierProducts
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.SupplierId == request.SupplierId, cancellationToken)
                ?? throw new MarketNotFoundException($"Proizvod dobavljača (ID={request.Id}) nije pronađen.");

            if (supplierProduct.CurrencyId != request.CurrencyId)
            {
                var currency = await db.Currencies.Where(x => x.Id == request.CurrencyId)
                    .Select(x => new { x.IsEnabled })
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new MarketNotFoundException($"Valuta (ID={request.CurrencyId}) nije pronađena.");

                if (!currency.IsEnabled)
                    throw new MarketBusinessRuleException("supplierProduct.currency.disabled", "Odabrana valuta nije omogućena.");
            }

            if (request.IsPreferred && !supplierProduct.IsPreferred)
                await SupplierProductPreferred.ClearOthersAsync(db, supplierProduct.ProductId, cancellationToken);

            supplierProduct.SupplierSku = request.SupplierSku.TrimToNull();
            supplierProduct.PurchasePrice = request.PurchasePrice;
            supplierProduct.CurrencyId = request.CurrencyId;
            supplierProduct.IsPreferred = request.IsPreferred;

            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}