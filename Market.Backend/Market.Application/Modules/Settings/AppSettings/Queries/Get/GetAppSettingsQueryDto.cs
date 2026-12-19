using Market.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Settings.AppSettings.Queries.Get
{
    public class GetAppSettingsQueryDto
    {
        public required int DefaultMinStockLevel { get; init; }
        public required int DefaultSaleCurrencyId { get; init; }
        public required string DefaultSaleCurrencyCode { get; init; }
        public required int RefundPeriodDays { get; init; }
        public required int ReportDefaultPeriodDays { get; init; }
        public required string CompanyName { get; init; }
        public required string? CompanyAddress { get; init; }
        public required string? CompanyTaxNumber { get; init; }
        public required DateTime? ModifiedAtUtc { get; init; }
        public required string? ModifiedByUserName { get; init; }
    }
}