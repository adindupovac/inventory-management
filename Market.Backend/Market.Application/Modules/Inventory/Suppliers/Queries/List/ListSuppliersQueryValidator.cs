namespace Market.Application.Modules.Inventory.Suppliers.Queries.List
{
    public class ListSuppliersQueryValidator : AbstractValidator<ListSuppliersQuery>
    {
        public ListSuppliersQueryValidator()
        {
            RuleFor(x => x.SortBy)
                .Must(ListSuppliersQuery.Sorting.IsAllowedColumn)
                .WithMessage($"Nepoznata kolona za sortiranje. Dozvoljene kolone: {ListSuppliersQuery.Sorting.AllowedColumns}.");

            RuleFor(x => x.SortDirection)
                .Must(SortMap<SupplierEntity>.IsAllowedDirection)
                .WithMessage("Smjer sortiranja mora biti 'asc' ili 'desc'.");
        }
    }
}