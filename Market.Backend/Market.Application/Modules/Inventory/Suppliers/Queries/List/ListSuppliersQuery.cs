namespace Market.Application.Modules.Inventory.Suppliers.Queries.List
{
    public class ListSuppliersQuery : BasePagedQuery<ListSuppliersQueryDto>
    {
        public static readonly SortMap<SupplierEntity> Sorting = new SortMap<SupplierEntity>("name")
            .Add("name", x => x.Name)
            .Add("contactPerson", x => x.ContactPerson)
            .Add("email", x => x.Email)
            .Add("city", x => x.City)
            .Add("defaultCurrencyCode", x => x.DefaultCurrency!.Code)
            .Add("isActive", x => x.IsActive);

        public string? Search { get; init; }
        public string? City { get; init; }
        public bool? IsActive { get; init; }
        public string? SortBy { get; init; }
        public string? SortDirection { get; init; }
    }
}