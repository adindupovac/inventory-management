using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Settings
{
    /// <summary>
    /// Application settings that the administrator changes on the Settings screen.
    /// The table always has exactly one row, with Id = <see cref="SingletonId"/>.
    /// </summary>
    public class AppSettingsEntity : BaseEntity
    {
        /// <summary>
        /// Id of the only row. Used by the seeder, the check constraint and the handlers.
        /// </summary>
        public const int SingletonId = 1;

        public int DefaultMinStockLevel { get; set; }
        public int DefaultSaleCurrencyId { get; set; }
        public CurrencyEntity? DefaultSaleCurrency { get; set; }
        public int RefundPeriodDays { get; set; }
        public int ReportDefaultPeriodDays { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyAddress { get; set; }
        public string? CompanyTaxNumber { get; set; }
        public int? ModifiedByUserId { get; set; }
        public MarketUserEntity? ModifiedByUser { get; set; }

        public static class Constraints
        {
            public const int CompanyNameMaxLength = 150;
            public const int CompanyAddressMaxLength = 200;
            public const int CompanyTaxNumberMaxLength = 13;
        }
    }
}