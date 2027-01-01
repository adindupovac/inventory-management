using Market.Application.Abstractions;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Market.Infrastructure.Pdf
{
    public class PurchaseOrderPdfGenerator : IPurchaseOrderPdfGenerator
    {
        private const string DateFormat = "dd.MM.yyyy.";
        private const string AmountFormat = "N2";
        private static readonly CultureInfo BosnianCulture = CultureInfo.GetCultureInfo("bs-Latn-BA");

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

                    content.Item().PaddingTop(20).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(3);
                            columns.ConstantColumn(50);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("R.br.");
                            header.Cell().Element(HeaderCell).Text("Proizvod");
                            header.Cell().Element(HeaderCell).Text("Šifra");
                            header.Cell().Element(HeaderCell).AlignRight().Text("Količina");
                            header.Cell().Element(HeaderCell).AlignRight().Text("Cijena");
                            header.Cell().Element(HeaderCell).AlignRight().Text("Iznos");
                        });

                        for (var i = 0; i < model.Items.Count; i++)
                        {
                            var item = model.Items[i];

                            table.Cell().Element(BodyCell).Text($"{i + 1}.");
                            table.Cell().Element(BodyCell).Text(item.ProductName);
                            table.Cell().Element(BodyCell).Text(item.ProductSku);
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Quantity.ToString(BosnianCulture));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.UnitPrice.ToString(AmountFormat, BosnianCulture));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.LineTotal.ToString(AmountFormat, BosnianCulture));
                        }
                    });

                    content.Item().PaddingTop(10).AlignRight()
                        .Text($"Ukupno: {model.TotalAmount.ToString(AmountFormat, BosnianCulture)} {model.CurrencyCode}")
                        .FontSize(12).Bold();
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Stranica ");
                    text.CurrentPageNumber();
                    text.Span(" od ");
                    text.TotalPages();
                });
            })).GeneratePdf();
        }

        private static IContainer HeaderCell(IContainer cell) =>
            cell.BorderBottom(1).PaddingVertical(5).PaddingRight(5).DefaultTextStyle(x => x.Bold());

        private static IContainer BodyCell(IContainer cell) =>
            cell.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingVertical(5).PaddingRight(5);
    }
}