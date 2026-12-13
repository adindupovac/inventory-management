using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Upload
{
    public class UploadSupplierLogoCommandHandler(IAppDbContext db, IFileStorage fileStorage) : IRequestHandler<UploadSupplierLogoCommand, UploadSupplierLogoCommandDto>
    {
        /// <summary>
        /// Served as /uploads/suppliers/...
        /// </summary>
        private const string SupplierLogosFolder = "suppliers";

        public async Task<UploadSupplierLogoCommandDto> Handle(UploadSupplierLogoCommand request, CancellationToken cancellationToken)
        {
            var supplier = await db.Suppliers.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new MarketNotFoundException($"Dobavljač (ID={request.Id}) nije pronađen.");

            var contentType = ImageFileSignature.DetectContentType(request.Content)!;
            var extension = ImageFileSignature.GetFileExtension(contentType);

            string newLogoUrl;
            await using (var content = new MemoryStream(request.Content, writable: false))
            {
                newLogoUrl = await fileStorage.SaveAsync(content, SupplierLogosFolder, extension, cancellationToken);
            }

            var oldLogoUrl = supplier.LogoUrl;
            supplier.LogoUrl = newLogoUrl;

            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await fileStorage.DeleteAsync(newLogoUrl, CancellationToken.None);
                throw;
            }

            if (oldLogoUrl is not null)
                await fileStorage.DeleteAsync(oldLogoUrl, cancellationToken);

            return new UploadSupplierLogoCommandDto { LogoUrl = newLogoUrl };
        }
    }
}