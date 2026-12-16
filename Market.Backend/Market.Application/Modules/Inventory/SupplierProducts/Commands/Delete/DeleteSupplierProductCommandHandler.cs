using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Delete
{
    public class DeleteSupplierProductCommandHandler(IAppDbContext db) : IRequestHandler<DeleteSupplierProductCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteSupplierProductCommand request, CancellationToken cancellationToken)
        {
            if (!await db.Suppliers.AnyAsync(x => x.Id == request.SupplierId, cancellationToken))
                throw new MarketNotFoundException($"Dobavljač (ID={request.SupplierId}) nije pronađen.");

            var supplierProduct = await db.SupplierProducts
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.SupplierId == request.SupplierId, cancellationToken)
                ?? throw new MarketNotFoundException($"Proizvod dobavljača (ID={request.Id}) nije pronađen.");

            db.SupplierProducts.Remove(supplierProduct);

            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}