using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Upload
{
    public class UploadSupplierLogoCommandDto
    {
        public required string LogoUrl { get; init; }
    }
}