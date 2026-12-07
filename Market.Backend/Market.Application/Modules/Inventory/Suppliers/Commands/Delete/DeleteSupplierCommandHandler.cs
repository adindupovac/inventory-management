using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Delete
{
    public class DeleteSupplierCommandHandler(IAppDbContext db) : IRequestHandler<DeleteSupplierCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await db.Suppliers.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new MarketNotFoundException($"Dobavljač (ID={request.Id}) nije pronađen.");

            db.Suppliers.Remove(supplier);
            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}