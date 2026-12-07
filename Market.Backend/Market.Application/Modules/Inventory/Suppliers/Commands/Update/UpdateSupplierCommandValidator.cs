using Market.Application.Modules.Inventory.Suppliers.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Update
{
    public class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
    {
        public UpdateSupplierCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.Name).NotEmpty().WithMessage("Naziv je obavezan.").MaximumLength(SupplierEntity.Constraints.NameMaxLength).WithMessage($"Naziv može imati najviše {SupplierEntity.Constraints.NameMaxLength} znakova.");

            RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Email je obavezan.").MaximumLength(SupplierEntity.Constraints.EmailMaxLength).WithMessage($"Email može imati najviše {SupplierEntity.Constraints.EmailMaxLength} znakova.").EmailAddress().WithMessage("Email nije u ispravnom formatu.");

            RuleFor(x => x.TaxNumber).Matches(SupplierRegex.TaxNumber).WithMessage("JIB mora imati tačno 13 cifara.").When(x => !string.IsNullOrWhiteSpace(x.TaxNumber));

            RuleFor(x => x.DefaultCurrencyId).GreaterThan(0).WithMessage("Valuta je obavezna.");

            RuleFor(x => x.ContactPerson).MaximumLength(SupplierEntity.Constraints.ContactPersonMaxLength).WithMessage($"Kontakt osoba može imati najviše {SupplierEntity.Constraints.ContactPersonMaxLength} znakova.");

            RuleFor(x => x.Phone).MaximumLength(SupplierEntity.Constraints.PhoneMaxLength).WithMessage($"Telefon može imati najviše {SupplierEntity.Constraints.PhoneMaxLength} znakova.");

            RuleFor(x => x.Address).MaximumLength(SupplierEntity.Constraints.AddressMaxLength).WithMessage($"Adresa može imati najviše {SupplierEntity.Constraints.AddressMaxLength} znakova.");

            RuleFor(x => x.City).MaximumLength(SupplierEntity.Constraints.CityMaxLength).WithMessage($"Grad može imati najviše {SupplierEntity.Constraints.CityMaxLength} znakova.");

            RuleFor(x => x.Note).MaximumLength(SupplierEntity.Constraints.NoteMaxLength).WithMessage($"Napomena može imati najviše {SupplierEntity.Constraints.NoteMaxLength} znakova.");
        }
    }
}