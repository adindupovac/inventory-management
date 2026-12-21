namespace Market.Application.Modules.Catalog.Products.Queries.List
{
    public class ListProductsQueryValidator : AbstractValidator<ListProductsQuery>
    {
        public ListProductsQueryValidator()
        {
            RuleFor(x => x.SortBy)
                .Must(ListProductsQuery.Sorting.IsAllowedColumn)
                .WithMessage($"Nepoznata kolona za sortiranje. Dozvoljene kolone: {ListProductsQuery.Sorting.AllowedColumns}.");

            RuleFor(x => x.SortDirection)
                .Must(SortMap<ProductEntity>.IsAllowedDirection)
                .WithMessage("Smjer sortiranja mora biti 'asc' ili 'desc'.");
        }
    }
}