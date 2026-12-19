using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Application.Modules.Settings.AppSettings.Commands.Update;
using Market.Application.Modules.Settings.AppSettings.Queries.Get;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SettingsTests.IntegrationTests
{
    [Collection(IntegrationTestCollection.Name)]
    public class SettingsIntegrationTests
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public SettingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private static UpdateAppSettingsCommand Body(
            GetAppSettingsQueryDto current,
            int? defaultMinStockLevel = null,
            int? defaultSaleCurrencyId = null,
            int? refundPeriodDays = null,
            int? reportDefaultPeriodDays = null,
            string? companyName = null
            ) => new()
            {
                DefaultMinStockLevel = defaultMinStockLevel ?? current.DefaultMinStockLevel,
                DefaultSaleCurrencyId = defaultSaleCurrencyId ?? current.DefaultSaleCurrencyId,
                RefundPeriodDays = refundPeriodDays ?? current.RefundPeriodDays,
                ReportDefaultPeriodDays = reportDefaultPeriodDays ?? current.ReportDefaultPeriodDays,
                CompanyName = companyName ?? current.CompanyName,
                CompanyAddress = current.CompanyAddress,
                CompanyTaxNumber = current.CompanyTaxNumber,
            };

        private static async Task<GetAppSettingsQueryDto> GetSettingsAsync(HttpClient client)
            => (await client.GetFromJsonAsync<GetAppSettingsQueryDto>("/Settings"))!;

        private static async Task RestoreAsync(HttpClient admin, GetAppSettingsQueryDto original)
            => (await admin.PutAsJsonAsync("/Settings", Body(original))).EnsureSuccessStatusCode();

        [Fact]
        public async Task Get_Settings_AsEmployee_ReturnsSettings()
        {
            //Arrange
            var employee = await _factory.GetAuthenticatedClientAsync(
                CustomWebApplicationFactory<Program>.EmployeeEmail,
                CustomWebApplicationFactory<Program>.EmployeePassword
            );

            //Act
            var response = await employee.GetAsync("/Settings");

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var settings = await response.Content.ReadFromJsonAsync<GetAppSettingsQueryDto>();
            Assert.Equal(1, settings!.DefaultSaleCurrencyId);
            Assert.Equal("BAM", settings.DefaultSaleCurrencyCode);
            Assert.False(string.IsNullOrWhiteSpace(settings.CompanyName));
        }

        [Fact]
        public async Task Get_Settings_WithoutToken_ReturnsUnauthorized()
        {
            // Arrange
            var anonymous = _factory.CreateClient();

            // Act
            var response = await anonymous.GetAsync("/Settings");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Put_Settings_AsAdmin_UpdatesValuesAndModifiedBy()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var original = await GetSettingsAsync(admin);

            try
            {
                // Act
                var response = await admin.PutAsJsonAsync("/Settings", Body(
                    original,
                    defaultMinStockLevel: original.DefaultMinStockLevel + 3,
                    refundPeriodDays: original.RefundPeriodDays + 1,
                    companyName: "  Test firma d.o.o.  ")
                );

                // Assert
                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

                var updated = await GetSettingsAsync(admin);
                Assert.Equal(original.DefaultMinStockLevel + 3, updated.DefaultMinStockLevel);
                Assert.Equal(original.RefundPeriodDays + 1, updated.RefundPeriodDays);
                Assert.Equal("Test firma d.o.o.", updated.CompanyName); // trimmed
                Assert.NotNull(updated.ModifiedAtUtc);
                Assert.False(string.IsNullOrWhiteSpace(updated.ModifiedByUserName));
            }
            finally
            {
                await RestoreAsync(admin, original);
            }
        }

        [Fact]
        public async Task Put_Settings_AsEmployee_ReturnsForbidden()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var original = await GetSettingsAsync(admin);
            var employee = await _factory.GetAuthenticatedClientAsync(
                CustomWebApplicationFactory<Program>.EmployeeEmail,
                CustomWebApplicationFactory<Program>.EmployeePassword
            );

            // Act
            var response = await employee.PutAsJsonAsync("/Settings", Body(
                original,
                defaultMinStockLevel: 99)
            );

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal(original.DefaultMinStockLevel, (await GetSettingsAsync(admin)).DefaultMinStockLevel);
        }

        [Theory]
        [InlineData("defaultMinStockLevel")]
        [InlineData("refundPeriodDays")]
        [InlineData("reportDefaultPeriodDays")]
        [InlineData("companyName")]
        public async Task Put_Settings_InvalidValue_ReturnsBadRequestForThatField(string field)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var original = await GetSettingsAsync(admin);
            var body = field switch
            {
                "defaultMinStockLevel" => Body(original, defaultMinStockLevel: -1),
                "refundPeriodDays" => Body(original, refundPeriodDays: -1),
                "reportDefaultPeriodDays" => Body(original, reportDefaultPeriodDays: 0),
                "companyName" => Body(original, companyName: ""),
                _ => throw new ArgumentOutOfRangeException(nameof(field))
            };

            // Act
            var response = await admin.PutAsJsonAsync("/Settings", body);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal(field, Assert.Single(error!.Errors!).Field);
        }

        [Fact]
        public async Task Put_Settings_UnknownCurrency_ReturnsNotFound()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var original = await GetSettingsAsync(admin);

            // Act
            var response = await admin.PutAsJsonAsync("/Settings", Body(
                original,
                defaultSaleCurrencyId: 999)
            );

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal(original.DefaultSaleCurrencyId, (await GetSettingsAsync(admin)).DefaultSaleCurrencyId);
        }

        [Fact]
        public async Task Put_Settings_DefaultMinStockLevel_AppliesToProductsWithoutOwnThreshold()
        {
            // Arrange: a product without its own threshold, with stock 6
            var admin = await _factory.GetAuthenticatedClientAsync();
            var original = await GetSettingsAsync(admin);
            var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>(
                "/ProductCategories?onlyEnabled=true");
            var name = $"Default {Guid.NewGuid():N}";
            (await admin.PostAsJsonAsync("/Products", new
            {
                Name = name,
                Sku = $"T-{Guid.NewGuid():N}",
                Price = 10m,
                StockQuantity = 6,
                MinStockLevel = (int?)null,
                CategoryId = categories!.Items[0].Id
            })).EnsureSuccessStatusCode();

            var url = $"/Products?belowMinStock=true&search={name}";

            try
            {
                // Act 1: default 5 → 6 is not below
                (await admin.PutAsJsonAsync("/Settings", Body(original, defaultMinStockLevel: 5))).EnsureSuccessStatusCode();
                var before = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(url);

                // Act 2: default 10 → 6 is below, without touching the product
                (await admin.PutAsJsonAsync("/Settings", Body(original, defaultMinStockLevel: 10))).EnsureSuccessStatusCode();
                var after = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(url);

                // Assert
                Assert.Empty(before!.Items);
                var product = Assert.Single(after!.Items);
                Assert.Null(product.MinStockLevel);
                Assert.Equal(10, product.EffectiveMinStockLevel);
            }
            finally
            {
                await RestoreAsync(admin, original);
            }
        }
    }
}