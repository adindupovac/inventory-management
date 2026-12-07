using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Update
{
    public class UpdateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<UpdateSupplierCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await db.Suppliers.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new MarketNotFoundException($"Dostavljač (ID={request.Id}) nije pronađen.");

            if (supplier.DefaultCurrencyId != request.DefaultCurrencyId)
            {
                var currency = await db.Currencies.Where(x => x.Id == request.DefaultCurrencyId).Select(x => new { x.IsEnabled }).FirstOrDefaultAsync(cancellationToken) ?? throw new MarketNotFoundException($"Valuta (ID:{request.DefaultCurrencyId}) nije pronađena.");

                if (!currency.IsEnabled)
                    throw new MarketBusinessRuleException("supplier.currency.disabled", "Odabrana valuta nije omogućena.");
            }

            var taxNumber = request.TaxNumber.TrimToNull();
            if (taxNumber is not null && await db.Suppliers.AnyAsync(x => x.Id != request.Id && x.TaxNumber == taxNumber, cancellationToken))
                throw new MarketConflictException("Dobavljač s ovim JIB-om već postoji.");

            supplier.Name = request.Name.Trim();
            supplier.ContactPerson = request.ContactPerson.TrimToNull();
            supplier.Email = request.Email.Trim();
            supplier.Phone = request.Phone.TrimToNull();
            supplier.Address = request.Address.TrimToNull();
            supplier.City = request.City.TrimToNull();
            supplier.TaxNumber = taxNumber;
            supplier.DefaultCurrencyId = request.DefaultCurrencyId;
            supplier.IsActive = request.IsActive;
            supplier.Note = request.Note.TrimToNull();

            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}