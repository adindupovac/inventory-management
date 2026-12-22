namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Create
{
    public class CreatePurchaseOrderCommandValidator : AbstractValidator<CreatePurchaseOrderCommand>
    {
        public CreatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.SupplierId)
                .GreaterThan(0)
                .WithMessage("Dobavljač je obavezan.");

            RuleFor(x => x.CurrencyId)
                .GreaterThan(0)
                .WithMessage("Valuta je obavezna.");

            RuleFor(x => x.Note)
                .MaximumLength(PurchaseOrderEntity.Constraints.NoteMaxLength)
                .WithMessage($"Napomena može imati najviše {PurchaseOrderEntity.Constraints.NoteMaxLength} znakova.");

            RuleFor(x => x.Items)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Narudžba mora imati bar jednu stavku.")
                .Must(items => items.Select(i => i.ProductId).Distinct().Count() == items.Count)
                .WithMessage("Isti proizvod se ne može pojaviti više puta u narudžbi.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId)
                    .GreaterThan(0)
                    .WithMessage("Proizvod je obavezan.");

                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Količina mora biti veća od 0.");

                item.RuleFor(i => i.UnitPrice)
                    .Cascade(CascadeMode.Stop)
                    .GreaterThan(0)
                    .WithMessage("Nabavna cijena mora biti veća od 0.")
                    .PrecisionScale(18, 2, true)
                    .WithMessage("Nabavna cijena može imati najviše dvije decimale.");
            });
        }
    }
}