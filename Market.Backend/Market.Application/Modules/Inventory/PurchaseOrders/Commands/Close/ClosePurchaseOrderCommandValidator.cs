namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Close
{
    public class ClosePurchaseOrderCommandValidator : AbstractValidator<ClosePurchaseOrderCommand>
    {
        public ClosePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.Reason)
                .NotEmpty()
                .WithMessage("Razlog zatvaranja je obavezan.")
                .MaximumLength(PurchaseOrderEntity.Constraints.CloseReasonMaxLength)
                .WithMessage("Razlog zatvaranja može najviše imati " +
                $"{PurchaseOrderEntity.Constraints.CloseReasonMaxLength} znakova.");
        }
    }
}