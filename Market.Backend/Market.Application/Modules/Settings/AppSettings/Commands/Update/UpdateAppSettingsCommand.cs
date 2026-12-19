namespace Market.Application.Modules.Settings.AppSettings.Commands.Update
{
    public class UpdateAppSettingsCommand : IRequest<Unit>
    {
        public int DefaultMinStockLevel { get; init; }
        public int DefaultSaleCurrencyId { get; init; }
        public int RefundPeriodDays { get; init; }
        public int ReportDefaultPeriodDays { get; init; }
        public required string CompanyName { get; init; }
        public string? CompanyAddress { get; init; }
        public string? CompanyTaxNumber { get; init; }
    }
}