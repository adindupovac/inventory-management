namespace Market.Application.Modules.Inventory.Suppliers.Queries.Lookup
{
    /// <summary>
    /// Supplier autocomplete (e.g. choosing a supplier when creating a purchase order):
    /// active suppliers whose name contains Term, at most MaxResults of them.
    /// </summary>
    public class SupplierLookupQuery : IRequest<List<SupplierLookupQueryDto>>
    {
        public const int MinTermLength = 2;
        public const int MaxResults = 10;

        public string? Term { get; init; }
    }
}