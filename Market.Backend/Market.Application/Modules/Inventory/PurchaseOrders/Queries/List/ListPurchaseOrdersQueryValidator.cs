namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.List
{
    public class ListPurchaseOrdersQueryValidator : AbstractValidator<ListPurchaseOrdersQuery>
    {
        public ListPurchaseOrdersQueryValidator()
        {
            RuleFor(x => x.DateTo)
               .GreaterThanOrEqualTo(x => x.DateFrom)
               .WithMessage("Krajnji datum ne može biti prije početnog.")
               .When(x => x.DateFrom is not null && x.DateTo is not null);
        }
    }
}