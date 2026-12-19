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
        public string? CompanyAddress { get; init; }
        public string? CompanyTaxNumber { get; init; }
        public DateTime? ModifiedAtUtc { get; init; }
        public string? ModifiedByUserName { get; init; }
    }
}