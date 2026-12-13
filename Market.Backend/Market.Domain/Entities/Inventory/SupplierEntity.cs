using Market.Domain.Common;
using Market.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Inventory
{
    public class SupplierEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? TaxNumber { get; set; }

        public int DefaultCurrencyId { get; set; }
        public CurrencyEntity? DefaultCurrency { get; set; }

        public bool IsActive { get; set; } = true;
        public string? Note { get; set; }
        public string? LogoUrl { get; set; }

        public static class Constraints
        {
            public const int NameMaxLength = 150;
            public const int ContactPersonMaxLength = 100;
            public const int EmailMaxLength = 254;
            public const int PhoneMaxLength = 30;
            public const int AddressMaxLength = 200;
            public const int CityMaxLength = 100;
            public const int TaxNumberMaxLength = 13;
            public const int NoteMaxLength = 1000;
            public const int LogoUrlMaxLength = 500;
        }
    }
}