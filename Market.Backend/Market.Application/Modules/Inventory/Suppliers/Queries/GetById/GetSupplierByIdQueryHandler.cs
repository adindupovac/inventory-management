using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Queries.GetById
{
    public class GetSupplierByIdQueryHandler(IAppDbContext db) : IRequestHandler<GetSupplierByIdQuery, GetSupplierByIdQueryDto>
    {
        public async Task<GetSupplierByIdQueryDto> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            return await db.Suppliers.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new GetSupplierByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                Phone = x.Phone,
                Address = x.Address,
                City = x.City,
                TaxNumber = x.TaxNumber,
                DefaultCurrencyId = x.DefaultCurrencyId,
                DefaultCurrencyCode = x.DefaultCurrency!.Code,
                IsActive = x.IsActive,
                Note = x.Note,
                LogoUrl = x.LogoUrl,
            }).FirstOrDefaultAsync(cancellationToken) ?? throw new MarketNotFoundException($"Dobavljač (ID={request.Id}) nije pronađen.");
        }
    }
}