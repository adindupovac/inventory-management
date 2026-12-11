namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQuery : BasePagedQuery<ListProductsQueryDto>
{
    /// <summary>Search by product name or SKU (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only products of this category. (optional)</summary>
    public int? CategoryId { get; init; }

    /// <summary>Only enabled (true) or only disabled (false) products. (optional)</summary>
    public bool? IsEnabled { get; init; }

    /// <summary>When true, only products whose stock is below their minimum level. (optional)</summary>
    public bool? BelowMinStock { get; init; }
}