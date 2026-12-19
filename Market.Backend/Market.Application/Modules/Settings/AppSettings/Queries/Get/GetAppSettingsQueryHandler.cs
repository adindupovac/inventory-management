using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Settings.AppSettings.Queries.Get
{
    public class GetAppSettingsQueryHandler(IAppDbContext db) : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
    {
        public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken cancellationToken)
        {
            return await db.AppSettings
                .AsNoTracking()
                .Where(x => x.Id == AppSettingsEntity.SingletonId)
                .Select(x => new GetAppSettingsQueryDto
                {
                    DefaultMinStockLevel = x.DefaultMinStockLevel,
                    DefaultSaleCurrencyId = x.DefaultSaleCurrencyId,
                    DefaultSaleCurrencyCode = x.DefaultSaleCurrency!.Code,
                    RefundPeriodDays = x.RefundPeriodDays,
                    ReportDefaultPeriodDays = x.ReportDefaultPeriodDays,
                    CompanyName = x.CompanyName,
                    CompanyAddress = x.CompanyAddress,
                    CompanyTaxNumber = x.CompanyTaxNumber,
                    ModifiedAtUtc = x.ModifiedAtUtc,
                    ModifiedByUserName = x.ModifiedByUser != null ? x.ModifiedByUser.Firstname + " " + x.ModifiedByUser.Lastname : null,
                }).FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException("Postavke aplikacije nisu pronađene.");
        }
    }
}