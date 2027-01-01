using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using Market.Application.Modules.Catalog.Products.Queries.GetById;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.List;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.ListReceipts;
using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Inventory;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Market.Tests.PurchaseOrderTests.IntegrationTests
{
    [Collection(IntegrationTestCollection.Name)]
    public class PurchaseOrderIntegrationTests
    {
        private const int BamId = 1;
        private const int EurId = 2;

        private readonly CustomWebApplicationFactory<Program> _factory;

        public PurchaseOrderIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private static async Task<int> ReadIdAsync(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            return body.GetProperty("id").GetInt32();
        }

        private static async Task<int> CreateSupplierAsync(HttpClient admin, bool isActive = true)
        {
            return await ReadIdAsync(await admin.PostAsJsonAsync("/Suppliers", new
            {
                Name = $"PoSupplier {Guid.NewGuid():N}",
                Email = $"{Guid.NewGuid():N}@test.local",
                DefaultCurrencyId = BamId,
                IsActive = isActive
            }));
        }

        private static async Task<int> CreateProductAsync(HttpClient admin, bool isEnabled = true)
        {
            var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>("/ProductCategories?onlyEnabled=true");

            return await ReadIdAsync(await admin.PostAsJsonAsync("/Products", new
            {
                Name = $"PoProduct {Guid.NewGuid():N}",
                Sku = $"PO-{Guid.NewGuid():N}",
                Price = 100m,
                PurchasePrice = 80m,
                StockQuantity = 7,
                CategoryId = categories!.Items[0].Id,
                IsEnabled = isEnabled
            }));
        }

        private static Task<HttpResponseMessage> PostOrderAsync(HttpClient client, int supplierId, int currencyId, params object[] items)
        {
            return client.PostAsJsonAsync("/PurchaseOrders", new
            {
                SupplierId = supplierId,
                CurrencyId = currencyId,
                Items = items
            });
        }

        private static object Item(int productId, int quantity = 1, decimal unitPrice = 10m) =>
            new { ProductId = productId, Quantity = quantity, UnitPrice = unitPrice };

        private static async Task<GetPurchaseOrderByIdQueryDto> GetOrderAsync(HttpClient client, int id) =>
            (await client.GetFromJsonAsync<GetPurchaseOrderByIdQueryDto>($"/PurchaseOrders/{id}"))!;

        private static async Task<int> CreateDraftOrderAsync(HttpClient admin)
        {
            var supplierId = await CreateSupplierAsync(admin);
            var productId = await CreateProductAsync(admin);

            return await ReadIdAsync(await PostOrderAsync(admin, supplierId, BamId, Item(productId)));
        }

        private static Task<HttpResponseMessage> SendOrderAsync(HttpClient client, int id) =>
            client.PutAsync($"/PurchaseOrders/{id}/send", null);

        private static Task<HttpResponseMessage> CancelOrderAsync(HttpClient client, int id) =>
            client.PutAsync($"/PurchaseOrders/{id}/cancel", null);

        private static Task<HttpResponseMessage> PostReceiptAsync(HttpClient client, int orderId, params object[] items) =>
            client.PostAsJsonAsync($"/PurchaseOrders/{orderId}/receipts", new { DeliveryNoteNumber = "OTP-2026-118", Items = items });

        private static object ReceiptItem(int purchaseOrderItemId, int quantity) =>
            new { PurchaseOrderItemId = purchaseOrderItemId, Quantity = quantity };

        private static Task<HttpResponseMessage> CloseOrderAsync(HttpClient client, int id, string reason) =>
            client.PutAsJsonAsync($"/PurchaseOrders/{id}/close", new { Reason = reason });

        // 20 pieces ordered, 15 received. The product had 7 in stock before that, so now it has 22.
        private static async Task<(int OrderId, int ProductId)> CreatePartiallyReceivedOrderAsync(HttpClient admin)
        {
            var productId = await CreateProductAsync(admin);
            var orderId = await ReadIdAsync(await PostOrderAsync(admin, await CreateSupplierAsync(admin), BamId, Item(productId, 20)));
            (await SendOrderAsync(admin, orderId)).EnsureSuccessStatusCode();

            var orderItemId = (await GetOrderAsync(admin, orderId)).Items[0].Id;
            (await PostReceiptAsync(admin, orderId, ReceiptItem(orderItemId, 15))).EnsureSuccessStatusCode();

            return (orderId, productId);
        }

        private async Task SetStatusInDatabaseAsync(int id, PurchaseOrderStatusType status)
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            var order = await db.PurchaseOrders.SingleAsync(x => x.Id == id);
            order.Status = status;
            await db.SaveChangesAsync();
        }

        [Fact]
        public async Task Create_InEur_ReturnsCreated_AndSavesRateAndBothTotals()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var firstProductId = await CreateProductAsync(admin);
            var secondProductId = await CreateProductAsync(admin);

            // Act
            var response = await PostOrderAsync(admin, supplierId, EurId,
                Item(firstProductId, quantity: 20, unitPrice: 82.50m),
                Item(secondProductId, quantity: 10, unitPrice: 45.00m));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var order = await GetOrderAsync(admin, await ReadIdAsync(response));
            Assert.Equal(PurchaseOrderStatusType.Draft, order.Status);
            Assert.Equal(supplierId, order.SupplierId);
            Assert.Equal("EUR", order.CurrencyCode);
            Assert.Equal(ExchangeRateEntity.EurRateToBam, order.ExchangeRateToBase);
            Assert.Equal(2100.00m, order.TotalAmount);
            Assert.Equal(4107.24m, order.TotalAmountBase); // 2100 × 1.95583 = 4107.243

            Assert.Equal(2, order.Items.Count);
            var firstItem = order.Items.Single(x => x.ProductId == firstProductId);
            Assert.Equal(20, firstItem.QuantityOrdered);
            Assert.Equal(0, firstItem.QuantityReceived);
            Assert.Equal(1650.00m, firstItem.LineTotal);
        }

        [Fact]
        public async Task Create_DoesNotChangeStock()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var productId = await CreateProductAsync(admin); // StockQuantity = 7

            // Act
            (await PostOrderAsync(admin, supplierId, BamId, Item(productId, quantity: 50))).EnsureSuccessStatusCode();

            // Assert
            var product = await admin.GetFromJsonAsync<GetProductByIdQueryDto>($"/Products/{productId}");
            Assert.Equal(7, product!.StockQuantity);
        }

        [Fact]
        public async Task Create_SecondOrderOfTheDay_GetsTheNextReferenceNumber()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var productId = await CreateProductAsync(admin);

            // Act
            var first = await GetOrderAsync(admin, await ReadIdAsync(await PostOrderAsync(admin, supplierId, BamId, Item(productId))));
            var second = await GetOrderAsync(admin, await ReadIdAsync(await PostOrderAsync(admin, supplierId, BamId, Item(productId))));

            // Assert
            Assert.Matches(@"^PO-\d{2}\.\d{2}\.\d{4}-\d{4}$", first.ReferenceNumber);
            Assert.Equal(int.Parse(first.ReferenceNumber[^4..]) + 1, int.Parse(second.ReferenceNumber[^4..]));
        }

        [Fact]
        public async Task Create_WithoutItems_ReturnsBadRequest()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);

            // Act
            var response = await PostOrderAsync(admin, supplierId, BamId);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("items", Assert.Single(error!.Errors!).Field);
        }

        [Fact]
        public async Task Create_WithQuantityZero_ReturnsBadRequestOnThatItem()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var firstProductId = await CreateProductAsync(admin);
            var secondProductId = await CreateProductAsync(admin);

            // Act
            var response = await PostOrderAsync(admin, supplierId, BamId,
                Item(firstProductId),
                Item(secondProductId, quantity: 0));

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("items[1].quantity", Assert.Single(error!.Errors!).Field);
        }

        [Fact]
        public async Task Create_InactiveSupplier_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin, isActive: false);
            var productId = await CreateProductAsync(admin);

            // Act
            var response = await PostOrderAsync(admin, supplierId, BamId, Item(productId));

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task Create_DisabledProduct_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var productId = await CreateProductAsync(admin, isEnabled: false);

            // Act
            var response = await PostOrderAsync(admin, supplierId, BamId, Item(productId));

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await admin.GetAsync($"/PurchaseOrders/{int.MaxValue}");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task List_FiltersBySupplierStatusAndPeriod()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin); // new supplier, so only this test's order is found
            var productId = await CreateProductAsync(admin);
            var id = await ReadIdAsync(await PostOrderAsync(admin, supplierId, BamId, Item(productId)));

            var orderDay = DateOnly.FromDateTime((await GetOrderAsync(admin, id)).OrderedAtUtc);
            var dayBefore = orderDay.AddDays(-1);

            async Task<PageResult<ListPurchaseOrdersQueryDto>> ListAsync(string filters) =>
                (await admin.GetFromJsonAsync<PageResult<ListPurchaseOrdersQueryDto>>(
                    $"/PurchaseOrders?supplierId={supplierId}{filters}"))!;

            // Act
            var bySupplier = await ListAsync("");
            var drafts = await ListAsync("&status=Draft");
            var sent = await ListAsync("&status=Sent");
            var onOrderDay = await ListAsync($"&dateFrom={orderDay:yyyy-MM-dd}&dateTo={orderDay:yyyy-MM-dd}");
            var untilDayBefore = await ListAsync($"&dateTo={dayBefore:yyyy-MM-dd}");

            // Assert
            Assert.Equal(id, Assert.Single(bySupplier.Items).Id);
            Assert.Equal(id, Assert.Single(drafts.Items).Id);
            Assert.Empty(sent.Items);
            Assert.Equal(id, Assert.Single(onOrderDay.Items).Id); // the whole last day is included
            Assert.Empty(untilDayBefore.Items);
        }

        [Fact]
        public async Task List_DateToBeforeDateFrom_ReturnsBadRequest()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await admin.GetAsync("/PurchaseOrders?dateFrom=2026-12-31&dateTo=2026-12-01");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("dateTo", Assert.Single(error!.Errors!).Field);
        }

        [Fact]
        public async Task Delete_SupplierOrProductUsedInPurchaseOrder_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var supplierId = await CreateSupplierAsync(admin);
            var productId = await CreateProductAsync(admin);
            var id = await ReadIdAsync(await PostOrderAsync(admin, supplierId, BamId, Item(productId)));

            // Act
            var deleteSupplier = await admin.DeleteAsync($"/Suppliers/{supplierId}");
            var deleteProduct = await admin.DeleteAsync($"/Products/{productId}");

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, deleteSupplier.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, deleteProduct.StatusCode);
            Assert.Single((await GetOrderAsync(admin, id)).Items); // the order is still complete
        }

        [Fact]
        public async Task Send_DraftOrder_ChangesStatusToSent()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);

            // Act
            var response = await SendOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.Sent, (await GetOrderAsync(admin, id)).Status);
        }

        [Fact]
        public async Task Send_AlreadySentOrder_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            (await SendOrderAsync(admin, id)).EnsureSuccessStatusCode();

            // Act
            var response = await SendOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.Sent, (await GetOrderAsync(admin, id)).Status);
        }

        [Fact]
        public async Task Send_CancelledOrder_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            (await CancelOrderAsync(admin, id)).EnsureSuccessStatusCode();

            // Act
            var response = await SendOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.Cancelled, (await GetOrderAsync(admin, id)).Status);
        }

        [Theory]
        [InlineData(false)] // Draft → Cancelled
        [InlineData(true)]  // Sent → Cancelled
        public async Task Cancel_DraftOrSentOrder_ChangesStatusToCancelled(bool sendFirst)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            if (sendFirst)
                (await SendOrderAsync(admin, id)).EnsureSuccessStatusCode();

            // Act
            var response = await CancelOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.Cancelled, (await GetOrderAsync(admin, id)).Status);
        }

        [Theory]
        [InlineData(PurchaseOrderStatusType.PartiallyReceived)]
        [InlineData(PurchaseOrderStatusType.Received)]
        public async Task Cancel_OrderWithReceivedGoods_ReturnsConflict(PurchaseOrderStatusType status)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            await SetStatusInDatabaseAsync(id, status);

            // Act
            var response = await CancelOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(status, (await GetOrderAsync(admin, id)).Status);
        }

        [Fact]
        public async Task SendAndCancel_UnknownId_ReturnNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var send = await SendOrderAsync(admin, int.MaxValue);
            var cancel = await CancelOrderAsync(admin, int.MaxValue);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, send.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        }

        [Fact]
        public async Task Receive_InTwoParts_UpdatesStockAndStatus_AndListsBothReceipts()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var productId = await CreateProductAsync(admin);
            var id = await ReadIdAsync(await PostOrderAsync(admin, await CreateSupplierAsync(admin), BamId, Item(productId, 20)));
            (await SendOrderAsync(admin, id)).EnsureSuccessStatusCode();
            var orderItemId = (await GetOrderAsync(admin, id)).Items[0].Id;

            // Act
            var first = await PostReceiptAsync(admin, id, ReceiptItem(orderItemId, 15));
            var statusAfterFirst = (await GetOrderAsync(admin, id)).Status;
            var second = await PostReceiptAsync(admin, id, ReceiptItem(orderItemId, 5));
            var statusAfterSecond = (await GetOrderAsync(admin, id)).Status;

            // Assert
            Assert.Equal(HttpStatusCode.Created, first.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.PartiallyReceived, statusAfterFirst);
            Assert.Equal(HttpStatusCode.Created, second.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.Received, statusAfterSecond);

            var product = await admin.GetFromJsonAsync<GetProductByIdQueryDto>($"/Products/{productId}");
            Assert.Equal(27, product!.StockQuantity); // 7 + 15 + 5

            var receipts = await admin.GetFromJsonAsync<List<ListPurchaseOrderReceiptsQueryDto>>(second.Headers.Location);
            Assert.Equal([5, 15], receipts!.Select(x => x.Items[0].Quantity)); // newest first
            Assert.All(receipts!, x => Assert.Equal(orderItemId, x.Items[0].PurchaseOrderItemId));
        }

        [Fact]
        public async Task Receive_WithQuantityZero_ReturnsBadRequestOnThatItem()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act: the validator runs before the handler, so the order does not have to exist
            var response = await PostReceiptAsync(admin, int.MaxValue, ReceiptItem(1, 5), ReceiptItem(2, 0));

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("items[1].quantity", Assert.Single(error!.Errors!).Field);
        }

        [Fact]
        public async Task Cancel_AfterPartialReceipt_ReturnsConflict()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var productId = await CreateProductAsync(admin);
            var id = await ReadIdAsync(await PostOrderAsync(admin, await CreateSupplierAsync(admin), BamId, Item(productId, 20)));
            (await SendOrderAsync(admin, id)).EnsureSuccessStatusCode();
            var orderItemId = (await GetOrderAsync(admin, id)).Items[0].Id;
            (await PostReceiptAsync(admin, id, ReceiptItem(orderItemId, 1))).EnsureSuccessStatusCode();

            // Act
            var response = await CancelOrderAsync(admin, id);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(PurchaseOrderStatusType.PartiallyReceived, (await GetOrderAsync(admin, id)).Status);
        }

        [Fact]
        public async Task Receipts_UnknownOrder_ReturnNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var list = await admin.GetAsync($"/PurchaseOrders/{int.MaxValue}/receipts");
            var create = await PostReceiptAsync(admin, int.MaxValue, ReceiptItem(1, 1));

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, list.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, create.StatusCode);
        }

        [Fact]
        public async Task Close_PartiallyReceivedOrder_SavesReasonAndTime_AndDoesNotChangeStock()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var (id, productId) = await CreatePartiallyReceivedOrderAsync(admin);
            var before = DateTime.UtcNow;

            // Act
            var response = await CloseOrderAsync(admin, id, "  Dobavljač nema preostalu količinu na stanju  ");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var order = await GetOrderAsync(admin, id);
            Assert.Equal(PurchaseOrderStatusType.Closed, order.Status);
            Assert.Equal("Dobavljač nema preostalu količinu na stanju", order.CloseReason);
            Assert.InRange(order.ClosedAtUtc!.Value, before, DateTime.UtcNow);
            Assert.Equal(15, order.Items[0].QuantityReceived); // the shortage of 5 stays visible

            var product = await admin.GetFromJsonAsync<GetProductByIdQueryDto>($"/Products/{productId}");
            Assert.Equal(22, product!.StockQuantity); // 7 + 15, the same as before closing
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Close_WithoutReason_ReturnsBadRequest_AndOrderStaysOpen(string reason)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var (id, _) = await CreatePartiallyReceivedOrderAsync(admin);

            // Act
            var response = await CloseOrderAsync(admin, id, reason);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("reason", Assert.Single(error!.Errors!).Field);
            Assert.Equal(PurchaseOrderStatusType.PartiallyReceived, (await GetOrderAsync(admin, id)).Status);
        }

        [Theory]
        [InlineData(PurchaseOrderStatusType.Draft)]
        [InlineData(PurchaseOrderStatusType.Sent)]
        [InlineData(PurchaseOrderStatusType.Received)]
        [InlineData(PurchaseOrderStatusType.Closed)]
        [InlineData(PurchaseOrderStatusType.Cancelled)]
        public async Task Close_OrderInWrongStatus_ReturnsConflict(PurchaseOrderStatusType status)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            await SetStatusInDatabaseAsync(id, status);

            // Act
            var response = await CloseOrderAsync(admin, id, "Razlog");

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var order = await GetOrderAsync(admin, id);
            Assert.Equal(status, order.Status);
            Assert.Null(order.CloseReason);
        }

        [Fact]
        public async Task Close_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await CloseOrderAsync(admin, int.MaxValue, "Razlog");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Pdf_ExistingOrder_ReturnsPdfFile()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var id = await CreateDraftOrderAsync(admin);
            var order = await GetOrderAsync(admin, id);

            // Act
            var response = await admin.GetAsync($"/PurchaseOrders/{id}/pdf");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
            Assert.Equal($"{order.ReferenceNumber}.pdf", response.Content.Headers.ContentDisposition!.FileNameStar);

            var content = await response.Content.ReadAsByteArrayAsync();
            Assert.Equal("%PDF-", Encoding.ASCII.GetString(content, 0, 5)); // every PDF file starts with this
        }

        [Fact]
        public async Task Pdf_UnknownId_ReturnsNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await admin.GetAsync($"/PurchaseOrders/{int.MaxValue}/pdf");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Pdf_WithoutToken_ReturnsUnauthorized()
        {
            // Arrange
            var anonymous = _factory.CreateClient();

            // Act
            var response = await anonymous.GetAsync("/PurchaseOrders/1/pdf");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}