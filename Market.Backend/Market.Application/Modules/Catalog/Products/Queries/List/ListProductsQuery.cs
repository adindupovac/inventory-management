namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQuery : BasePagedQuery<ListProductsQueryDto>
{
    /// <summary>
    /// Columns the product list can be sorted by.
    /// </summary>
    public static readonly SortMap<ProductEntity> Sorting = new SortMap<ProductEntity>("name")
        .Add("name", x => x.Name)
        .Add("sku", x => x.Sku)
        .Add("price", x => x.Price)
        .Add("stockQuantity", x => x.StockQuantity)
        .Add("categoryName", x => x.Category!.Name);

    /// <summary>Search by product name or SKU (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only products of this category. (optional)</summary>
    public int? CategoryId { get; init; }

    /// <summary>Only enabled (true) or only disabled (false) products. (optional)</summary>
    public bool? IsEnabled { get; init; }

    /// <summary>When true, only products whose stock is below their minimum level. (optional)</summary>
    public bool? BelowMinStock { get; init; }

    /// <summary>Column to sort by: name, sku, price, stockQuantity, categoryName. Default: name. (optional)</summary>
    public string? SortBy { get; init; }

    /// <summary>asc or desc. Default: asc. (optional)</summary>
    public string? SortDirection { get; init; }
}