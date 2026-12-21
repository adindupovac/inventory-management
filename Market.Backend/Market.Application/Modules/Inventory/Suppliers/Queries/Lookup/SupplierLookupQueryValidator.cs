namespace Market.Application.Modules.Inventory.Suppliers.Queries.Lookup
{
    public class SupplierLookupQueryValidator : AbstractValidator<SupplierLookupQuery>
    {
        public SupplierLookupQueryValidator()
        {
            RuleFor(x => x.Term)
             .Cascade(CascadeMode.Stop)
             .Must(term => term is not null && term.Trim().Length >= SupplierLookupQuery.MinTermLength)
             .WithMessage($"Pojam za pretragu mora imati najmanje {SupplierLookupQuery.MinTermLength} znaka.")
             .MaximumLength(SupplierEntity.Constraints.NameMaxLength)
             .WithMessage($"Pojam za pretragu može imati najviše {SupplierEntity.Constraints.NameMaxLength} znakova.");
        }
    }
}