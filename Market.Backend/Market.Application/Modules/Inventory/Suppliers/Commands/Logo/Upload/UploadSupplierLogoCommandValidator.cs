using Market.Shared.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Upload
{
    public class UploadSupplierLogoCommandValidator : AbstractValidator<UploadSupplierLogoCommand>
    {
        private const string FileFieldName = "File";

        private static bool IsSupportedContentType(string contentType) =>
            ImageFileSignature.SupportedContentTypes.Contains(
                contentType, StringComparer.OrdinalIgnoreCase);

        public UploadSupplierLogoCommandValidator(IOptions<SupplierLogoOptions> options)
        {
            var maxBytes = options.Value.MaxFileSizeBytes;
            var maxMb = maxBytes / (1024.0 * 1024.0);

            RuleFor(x => x.Id).GreaterThan(0);

            RuleFor(x => x.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Odaberite sliku.")
                .Must(x => x.Length <= maxBytes).WithMessage($"Logo može imati najviše {maxMb:0.##} MB.")
                .OverridePropertyName(FileFieldName);

            RuleFor(x => x.ContentType)
                .Must(IsSupportedContentType)
                    .WithMessage("Dozvoljeni formati slike su JPEG, PNG i WEBP.")
                .OverridePropertyName(FileFieldName);

            RuleFor(x => x)
                .Must(x => string.Equals(ImageFileSignature.DetectContentType(x.Content), x.ContentType, StringComparison.OrdinalIgnoreCase))
                    .WithMessage("Sadržaj fajla nije ispravna JPEG, PNG ili WEBP slika.")
                .OverridePropertyName(FileFieldName)
                .When(x => x.Content.Length > 0 && IsSupportedContentType(x.ContentType));
        }
    }
}