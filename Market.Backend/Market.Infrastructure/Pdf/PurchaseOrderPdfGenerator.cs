using Market.Application.Abstractions;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Globalization;

namespace Market.Infrastructure.Pdf
{
    public class PurchaseOrderPdfGenerator : IPurchaseOrderPdfGenerator
    {
        private const string DateFormat = "dd.MM.yyyy.";

        public byte[] Generate(PurchaseOrderPdfModel model)
        {
            return Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().PaddingBottom(20).Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text(model.CompanyName).FontSize(14).Bold();

                        if (!string.IsNullOrWhiteSpace(model.CompanyAddress))
                            column.Item().Text(model.CompanyAddress);

                        if (!string.IsNullOrWhiteSpace(model.CompanyTaxNumber))
                            column.Item().Text($"ID broj: {model.CompanyTaxNumber}");
                    });

                    row.RelativeItem().AlignRight().Column(column =>
                    {
                        column.Item().Text("NARUDŽBA DOBAVLJAČU").FontSize(14).Bold();
                        column.Item().Text($"Broj: {model.ReferenceNumber}");
                        column.Item().Text($"Datum: {model.OrderedAtUtc.ToString(DateFormat, CultureInfo.InvariantCulture)}");

                        if (model.ExpectedDeliveryDate is not null)
                            column.Item().Text($"Očekivana isporuka: {model.ExpectedDeliveryDate.Value.ToString(DateFormat,
                                CultureInfo.InvariantCulture)}");
                    });
                });

                page.Content().Column(content =>
                {
                    content.Item().Text("Dobavljač").Bold();
                    content.Item().Text(model.SupplierName);

                    if (!string.IsNullOrWhiteSpace(model.SupplierAddress))
                        content.Item().Text(model.SupplierAddress);

                    if (!string.IsNullOrWhiteSpace(model.SupplierCity))
                        content.Item().Text(model.SupplierCity);

                    if (!string.IsNullOrWhiteSpace(model.SupplierTaxNumber))
                        content.Item().Text($"ID broj: {model.SupplierTaxNumber}");

                    content.Item().Text(model.SupplierEmail);
                });
            })).GeneratePdf();
        }
    }
}