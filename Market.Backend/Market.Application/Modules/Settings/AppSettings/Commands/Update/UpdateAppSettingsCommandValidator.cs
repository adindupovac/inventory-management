using Market.Application.Modules.Inventory.Suppliers.Common;

namespace Market.Application.Modules.Settings.AppSettings.Commands.Update
{
    public class UpdateAppSettingsCommandValidator : AbstractValidator<UpdateAppSettingsCommand>
    {
        public UpdateAppSettingsCommandValidator()
        {
            RuleFor(x => x.DefaultMinStockLevel)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Zadani minimalni prag ne može biti negativan.");

            RuleFor(x => x.DefaultSaleCurrencyId)
                .GreaterThan(0)
                .WithMessage("Zadana valuta prodaje je obavezna.");

            RuleFor(x => x.RefundPeriodDays)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Rok za povrat ne može biti negativan.");

            RuleFor(x => x.ReportDefaultPeriodDays)
                .GreaterThan(0)
                .WithMessage("Zadani period izvještaja mora biti veći od 0.");

            RuleFor(x => x.CompanyName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Naziv firme je obavezan.")
                .MaximumLength(AppSettingsEntity.Constraints.CompanyNameMaxLength)
                .WithMessage($"Naziv firme može najviše imati {AppSettingsEntity.Constraints.CompanyNameMaxLength} znakova.");

            RuleFor(x => x.CompanyAddress)
                .MaximumLength(AppSettingsEntity.Constraints.CompanyAddressMaxLength)
                .WithMessage($"Adresa firme može imati najviše {AppSettingsEntity.Constraints.CompanyAddressMaxLength} znakova.");

            RuleFor(x => x.CompanyTaxNumber)
                .Matches(SupplierRegex.TaxNumber)
                .WithMessage("JIB mora imati tačno 13 cifara.")
                .When(x => !string.IsNullOrWhiteSpace(x.CompanyTaxNumber));
        }
    }
}