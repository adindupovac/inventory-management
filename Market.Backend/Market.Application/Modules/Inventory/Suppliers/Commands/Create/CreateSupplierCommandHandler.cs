using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Create
{
    public class CreateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<CreateSupplierCommand, int>
    {
        public async Task<int> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var currency = await db.Currencies.Where(x => x.Id == request.DefaultCurrencyId).Select(x => new { x.IsEnabled }).FirstOrDefaultAsync(cancellationToken) ?? throw new MarketNotFoundException($"Valuta (ID={request.DefaultCurrencyId}) nije pronađena.");

            if (!currency.IsEnabled)
                throw new MarketBusinessRuleException("supplier.currency.disabled", "Odabrana valuta nije omogućena.");

            var taxNumber = request.TaxNumber.TrimToNull();
            if (taxNumber is not null && await db.Suppliers.AnyAsync(x => x.TaxNumber == taxNumber, cancellationToken))
                throw new MarketConflictException("Dobavljač s ovim JIB-om već postoji.");

            var supplier = new SupplierEntity
            {
                Name = request.Name.Trim(),
                ContactPerson = request.ContactPerson.TrimToNull(),
                Email = request.Email.Trim(),
                Phone = request.Phone.TrimToNull(),
                Address = request.Address.TrimToNull(),
                City = request.City.TrimToNull(),
                TaxNumber = taxNumber,
                DefaultCurrencyId = request.DefaultCurrencyId,
                IsActive = request.IsActive,
                Note = request.Note.TrimToNull(),
            };

            db.Suppliers.Add(supplier);
            await db.SaveChangesAsync(cancellationToken);
            return supplier.Id;
        }
    }
}