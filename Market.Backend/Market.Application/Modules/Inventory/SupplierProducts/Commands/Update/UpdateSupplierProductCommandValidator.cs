using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.SupplierProducts.Commands.Update
{
    public class UpdateSupplierProductCommandValidator : AbstractValidator<UpdateSupplierProductCommand>
    {
        public UpdateSupplierProductCommandValidator()
        {
            RuleFor(x => x.SupplierId)
                .GreaterThan(0);

            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.CurrencyId)
                .GreaterThan(0)
                .WithMessage("Valuta je obavezna.");

            RuleFor(x => x.PurchasePrice)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Nabavna cijena mora biti veća od 0.")
                .PrecisionScale(18, 2, true)
                .WithMessage("Nabavna cijena može imati najviše dvije decimale.");

            RuleFor(x => x.SupplierSku)
                .MaximumLength(SupplierProductEntity.Constraints.SupplierSkuMaxLength)
                .WithMessage($"Šifra dobavljača može najviše imati {SupplierProductEntity.Constraints.SupplierSkuMaxLength} znakova.");
        }
    }
}