using Market.Application.Modules.Settings.AppSettings.Common;

namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<ListProductsQuery, PageResult<ListProductsQueryDto>>
{
    public async Task<PageResult<ListProductsQueryDto>> Handle(
        ListProductsQuery request, CancellationToken ct)
    {
        var defaultMinStockLevel = await AppSettingsReader.GetDefaultMinStockLevelAsync(ctx, ct);

        var q = ctx.Products.AsNoTracking();

        // Visitors and customers see only what can be ordered: enabled products in enabled categories.
        // The administrator sees everything (the admin product list also shows disabled products).
        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.IsEnabled && x.Category!.IsEnabled);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x => x.Name.ToLower().Contains(searchTerm)
                          || x.Sku.ToLower().Contains(searchTerm));
        }

        if (request.CategoryId is not null)
        {
            q = q.Where(x => x.CategoryId == request.CategoryId);
        }

        if (request.IsEnabled is not null)
        {
            q = q.Where(x => x.IsEnabled == request.IsEnabled);
        }

        // Products without their own threshold use the default from settings
        if (request.BelowMinStock == true)
        {
            q = q.Where(x => x.StockQuantity < (x.MinStockLevel ?? defaultMinStockLevel));
        }

        // Sorting by the column the client chose.
        // ThenBy(Id) makes the order stable (e.g. many products with the same price), so paging never skips or repeats rows.
        var projectedQuery = ListProductsQuery.Sorting.Apply(q, request.SortBy, request.SortDirection)
            .ThenBy(x => x.Id)
            .Select(x => new ListProductsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                IsEnabled = x.IsEnabled,
                Description = x.Description,
                Sku = x.Sku,
                PurchasePrice = x.PurchasePrice,
                MinStockLevel = x.MinStockLevel,
                EffectiveMinStockLevel = x.MinStockLevel ?? defaultMinStockLevel,
                IsBelowMinStock = x.StockQuantity < (x.MinStockLevel ?? defaultMinStockLevel),
                Price = x.Price,
                StockQuantity = x.StockQuantity,
                CategoryName = x.Category!.Name,
                ImageUrl = x.ImageUrl
            });

        return await PageResult<ListProductsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}