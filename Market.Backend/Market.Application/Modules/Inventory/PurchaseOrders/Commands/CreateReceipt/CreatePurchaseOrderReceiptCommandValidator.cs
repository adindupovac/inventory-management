namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.CreateReceipt
{
    public class CreatePurchaseOrderReceiptCommandValidator : AbstractValidator<CreatePurchaseOrderReceiptCommand>
    {
        public CreatePurchaseOrderReceiptCommandValidator()
        {
            RuleFor(x => x.DeliveryNoteNumber)
                .MaximumLength(GoodsReceiptEntity.Constraints.DeliveryNoteNumberMaxLength)
                .WithMessage("Broj otpremnice može imati najviše " +
                $"{GoodsReceiptEntity.Constraints.DeliveryNoteNumberMaxLength} znakova.");

            RuleFor(x => x.Note)
                .MaximumLength(GoodsReceiptEntity.Constraints.NoteMaxLength)
                .WithMessage("Napomena može imati najviše " +
                $"{GoodsReceiptEntity.Constraints.NoteMaxLength} znakova.");

            RuleFor(x => x.Items)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Prijem mora imati bar jednu stavku.")
                .Must(items => items.Select(i => i.PurchaseOrderItemId).Distinct().Count() == items.Count)
                .WithMessage("Ista stavka narudžbe se ne može pojaviti više puta u prijemu.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.PurchaseOrderItemId)
                .GreaterThan(0)
                .WithMessage("Stavka narudžbe je obavezna.");

                item.RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Primljena količina mora biti veća od 0.");
            });
        }
    }
}