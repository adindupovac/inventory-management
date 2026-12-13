using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Upload
{
    public class UploadSupplierLogoCommand : IRequest<UploadSupplierLogoCommandDto>
    {
        public int Id { get; set; }
        public byte[] Content { get; set; } = [];
        public string ContentType { get; set; } = string.Empty;
    }
}