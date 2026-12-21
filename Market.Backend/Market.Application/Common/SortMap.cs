using System.Linq.Expressions;

namespace Market.Application.Common
{
    /// <summary>
    /// Allowed sort columns of one list query: column name (as the client sends it) → key on the entity.
    /// The validator uses it to check SortBy / SortDirection, the handler uses it to sort.
    /// </summary>
    public sealed class SortMap<TEntity>
    {
        private readonly Dictionary<string, Expression<Func<TEntity, object?>>> _columns = new(StringComparer.OrdinalIgnoreCase);

        private readonly string _defaultColumn;

        public SortMap(string defaultColumn)
        {
            _defaultColumn = defaultColumn;
        }

        public SortMap<TEntity> Add(string column, Expression<Func<TEntity, object?>> keySelector)
        {
            _columns.Add(column, keySelector);
            return this;
        }

        public string AllowedColumns => string.Join(", ", _columns.Keys);

        public bool IsAllowedColumn(string? column) =>
            string.IsNullOrWhiteSpace(column) || _columns.ContainsKey(column.Trim());

        public static bool IsAllowedDirection(string? direction) =>
            string.IsNullOrWhiteSpace(direction)
            || direction.Trim().Equals("asc", StringComparison.OrdinalIgnoreCase)
            || direction.Trim().Equals("desc", StringComparison.OrdinalIgnoreCase);

        public IOrderedQueryable<TEntity> Apply(IQueryable<TEntity> query, string? sortBy, string? sortDirection)
        {
            var column = string.IsNullOrWhiteSpace(sortBy) ? _defaultColumn : sortBy.Trim();
            var keySelector = _columns[column];
            var descending = sortDirection?.Trim().Equals("desc", StringComparison.OrdinalIgnoreCase) == true;

            return descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
        }
    }
}