using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.List
{
    public class ListSuppliersQueryHandler(IAppDbContext db) : IRequestHandler<ListSuppliersQuery, PageResult<ListSuppliersQueryDto>>
    {
        public async Task<PageResult<ListSuppliersQueryDto>> Handle(ListSuppliersQuery request, CancellationToken cancellationToken)
        {
            var q = db.Suppliers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.ToLower().Trim();
                q = q.Where(x => x.Name.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var city = request.City.ToLower().Trim();
                q = q.Where(x => x.City != null && x.City.ToLower().Contains(city));
            }

            if (request.IsActive is not null)
                q = q.Where(x => x.IsActive == request.IsActive);

            var projected = ListSuppliersQuery.Sorting.Apply(q, request.SortBy, request.SortDirection)
                .ThenBy(x => x.Id)
                .Select(x => new ListSuppliersQueryDto
                {
                    Id = x.Id,
                    DefaultCurrencyCode = x.DefaultCurrency!.Code,
                    Email = x.Email,
                    IsActive = x.IsActive,
                    Name = x.Name,
                    City = x.City,
                    ContactPerson = x.ContactPerson,
                    Phone = x.Phone,
                    LogoUrl = x.LogoUrl,
                });

            return await PageResult<ListSuppliersQueryDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}