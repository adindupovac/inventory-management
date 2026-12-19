namespace Market.Application.Modules.Settings.AppSettings.Commands.Update
{
    public class UpdateAppSettingsCommandHandler(IAppDbContext db, IAppCurrentUser user) : IRequestHandler<UpdateAppSettingsCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateAppSettingsCommand request, CancellationToken cancellationToken)
        {
            var userId = user.UserId ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

            var settings = await db.AppSettings.FirstOrDefaultAsync(x => x.Id == AppSettingsEntity.SingletonId, cancellationToken)
                ?? throw new MarketNotFoundException("Postavke aplikacije nisu pronađene.");

            if (settings.DefaultSaleCurrencyId != request.DefaultSaleCurrencyId)
            {
                var currency = await db.Currencies
                    .Where(x => x.Id == request.DefaultSaleCurrencyId)
                    .Select(x => new { x.IsEnabled })
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new MarketNotFoundException($"Valuta (ID={request.DefaultSaleCurrencyId}) nije pronađena.");

                if (!currency.IsEnabled)
                    throw new MarketBusinessRuleException("settings.currency.disabled", "Odabrana valuta nije omogućena.");
            }

            settings.DefaultMinStockLevel = request.DefaultMinStockLevel;
            settings.DefaultSaleCurrencyId = request.DefaultSaleCurrencyId;
            settings.RefundPeriodDays = request.RefundPeriodDays;
            settings.ReportDefaultPeriodDays = request.ReportDefaultPeriodDays;
            settings.CompanyName = request.CompanyName.Trim();
            settings.CompanyAddress = request.CompanyAddress.TrimToNull();
            settings.CompanyTaxNumber = request.CompanyTaxNumber.TrimToNull();
            settings.ModifiedByUserId = userId;

            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}