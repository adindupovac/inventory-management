using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Inventory;
using Market.Domain.Entities.Settings;

namespace Market.Tests.PurchaseOrderTests.UnitTests
{
    public class GetPurchaseOrderPdfUnitTests
    {
        private const int OrderId = 1;

        private readonly string _databaseName = Guid.NewGuid().ToString();
        private readonly FakePdfGenerator _pdfGenerator = new();

        private DatabaseContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(_databaseName)
                .Options;

            return new DatabaseContext(options, TimeProvider.System);
        }

        private async Task AddSettingsAndOrderAsync()
        {
            await using var db = CreateContext();

            db.AppSettings.Add(new AppSettingsEntity
            {
                Id = AppSettingsEntity.SingletonId,
                CompanyName = "Zalihe d.o.o.",
                CompanyAddress = "Maršala Tita 1, Sarajevo",
                CompanyTaxNumber = "4200000000002"
            });

            db.PurchaseOrders.Add(new PurchaseOrderEntity
            {
                Id = OrderId,
                ReferenceNumber = "PO-01.01.2027-0001",
                OrderedAtUtc = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc),
                Supplier = new SupplierEntity { Name = "Čelik d.o.o.", Email = "info@celik.ba", City = "Zenica" },
                Currency = new CurrencyEntity { Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2 },
                TotalAmount = 250m,
                TotalAmountBase = 488.96m,
                Items = new List<PurchaseOrderItemEntity>
                {
                    new()
                    {
                        Product = new ProductEntity { Name = "Laptop", Sku = "LAP-001" },
                        QuantityOrdered = 10,
                        QuantityReceived = 4,
                        UnitPrice = 25m,
                        LineTotal = 250m
                    }
                }
            });

            await db.SaveChangesAsync();
        }

        private async Task<GetPurchaseOrderPdfQueryDto> GetPdfAsync(int id)
        {
            await using var db = CreateContext();
            var handler = new GetPurchaseOrderPdfQueryHandler(db, _pdfGenerator);

            return await handler.Handle(new GetPurchaseOrderPdfQuery { Id = id }, CancellationToken.None);
        }

        [Fact]
        public async Task Handle_ExistingOrder_SendsCompanySupplierAndOrderToGenerator()
        {
            // Arrange
            await AddSettingsAndOrderAsync();

            // Act
            var pdf = await GetPdfAsync(OrderId);

            // Assert
            Assert.Equal("PO-01.01.2027-0001.pdf", pdf.FileName);
            Assert.Equal(FakePdfGenerator.Content, pdf.Content);

            var model = _pdfGenerator.Model!;
            Assert.Equal("Zalihe d.o.o.", model.CompanyName);
            Assert.Equal("4200000000002", model.CompanyTaxNumber);
            Assert.Equal("Čelik d.o.o.", model.SupplierName);
            Assert.Equal("Zenica", model.SupplierCity);
            Assert.Equal("PO-01.01.2027-0001", model.ReferenceNumber);
        }

        [Fact]
        public async Task Handle_OrderInEur_SendsOrderedQuantityAndTotalInEur()
        {
            // Arrange
            await AddSettingsAndOrderAsync();

            // Act
            await GetPdfAsync(OrderId);

            // Assert
            var model = _pdfGenerator.Model!;
            Assert.Equal("EUR", model.CurrencyCode);
            Assert.Equal(250m, model.TotalAmount); // not 488.96 (KM)

            var item = Assert.Single(model.Items);
            Assert.Equal("Laptop", item.ProductName);
            Assert.Equal(10, item.Quantity); // ordered, not received (4)
            Assert.Equal(250m, item.LineTotal);
        }

        [Fact]
        public async Task Handle_UnknownOrder_ThrowsNotFound_AndDoesNotGeneratePdf()
        {
            // Arrange
            await AddSettingsAndOrderAsync();

            // Act + Assert
            await Assert.ThrowsAsync<MarketNotFoundException>(() => GetPdfAsync(999));
            Assert.Null(_pdfGenerator.Model);
        }

        /// <summary>
        /// Doesn't create a real PDF, only remembers what the handler sent to it.
        /// </summary>
        private sealed class FakePdfGenerator : IPurchaseOrderPdfGenerator
        {
            public static readonly byte[] Content = [1, 2, 3];

            public PurchaseOrderPdfModel? Model { get; private set; }

            public byte[] Generate(PurchaseOrderPdfModel model)
            {
                Model = model;
                return Content;
            }
        }
    }
}