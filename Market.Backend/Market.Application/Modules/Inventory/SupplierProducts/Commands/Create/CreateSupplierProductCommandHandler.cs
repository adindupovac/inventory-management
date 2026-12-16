using Market.Application.Modules.Inventory.SupplierProducts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Create
{
    public class CreateSupplierProductCommandHandler(IAppDbContext db) : IRequestHandler<CreateSupplierProductCommand, int>
    {
        public async Task<int> Handle(CreateSupplierProductCommand request, CancellationToken cancellationToken)
        {
            if (!await db.Suppliers.AnyAsync(x => x.Id == request.SupplierId, cancellationToken))
                throw new MarketNotFoundException($"Dobavljač (ID={request.SupplierId}) nije pronađen.");

            if (!await db.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
                throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

            var currency = await db.Currencies.Where(x => x.Id == request.CurrencyId)
                .Select(x => new { x.IsEnabled })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException($"Valuta (ID={request.CurrencyId}) nije pronađena.");

            if (!currency.IsEnabled)
                throw new MarketBusinessRuleException("supplierProduct.currency.disabled", "Odabrana valuta nije omogućena.");

            if (await db.SupplierProducts.AnyAsync(x => x.SupplierId == request.SupplierId
                && x.ProductId == request.ProductId, cancellationToken))
                throw new MarketConflictException("Ovaj proizvod je već dodan ovom dobavljaču.");

            if (request.IsPreferred)
                await SupplierProductPreferred.ClearOthersAsync(db, request.ProductId, cancellationToken);

            var supplierProduct = new SupplierProductEntity
            {
                SupplierId = request.SupplierId,
                ProductId = request.ProductId,
                SupplierSku = request.SupplierSku.TrimToNull(),
                PurchasePrice = request.PurchasePrice,
                CurrencyId = request.CurrencyId,
                IsPreferred = request.IsPreferred,
            };

            db.SupplierProducts.Add(supplierProduct);

            await db.SaveChangesAsync(cancellationToken);
            return supplierProduct.Id;
        }
    }
}