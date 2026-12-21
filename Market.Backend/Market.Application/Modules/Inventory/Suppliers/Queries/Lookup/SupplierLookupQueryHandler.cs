namespace Market.Application.Modules.Inventory.Suppliers.Queries.Lookup
{
    public class SupplierLookupQueryHandler(IAppDbContext db) : IRequestHandler<SupplierLookupQuery, List<SupplierLookupQueryDto>>
    {
        public async Task<List<SupplierLookupQueryDto>> Handle(SupplierLookupQuery request, CancellationToken cancellationToken)
        {
            var term = (request.Term ?? string.Empty).Trim().ToLower();

            return await db.Suppliers
                .AsNoTracking()
                .Where(x => x.IsActive && x.Name.ToLower().Contains(term))
                .OrderByDescending(x => x.Name.ToLower().StartsWith(term))
                .ThenBy(x => x.Name)
                .ThenBy(x => x.Id)
                .Take(SupplierLookupQuery.MaxResults)
                .Select(x => new SupplierLookupQueryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                })
                .ToListAsync(cancellationToken);
        }
    }
}