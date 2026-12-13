using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Delete
{
    public class DeleteSupplierLogoCommandHandler(IAppDbContext db, IFileStorage fileStorage) : IRequestHandler<DeleteSupplierLogoCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteSupplierLogoCommand request, CancellationToken cancellationToken)
        {
            var supplier = await db.Suppliers.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new MarketNotFoundException($"Dobavljač (ID={request.Id}) nije pronađen.");

            if (supplier.LogoUrl is null)
                return Unit.Value;

            var oldLogoUrl = supplier.LogoUrl;
            supplier.LogoUrl = null;
            await db.SaveChangesAsync(cancellationToken);

            await fileStorage.DeleteAsync(oldLogoUrl, cancellationToken);

            return Unit.Value;
        }
    }
}