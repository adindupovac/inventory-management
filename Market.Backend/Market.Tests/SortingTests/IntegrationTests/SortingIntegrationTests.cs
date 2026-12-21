using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Application.Modules.Inventory.Suppliers.Queries.List;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.SortingTests.IntegrationTests
{
    [Collection(IntegrationTestCollection.Name)]
    public class SortingIntegrationTests
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public SortingIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        /// <summary>Short unique text, so each test sees only the rows it created.</summary>
        private static string NewPrefix() => $"Sort{Guid.NewGuid().ToString("N")[..8]}";

        private static async Task CreateProductAsync(HttpClient admin, int categoryId, string name, decimal price)
        {
            var response = await admin.PostAsJsonAsync("/Products", new
            {
                Name = name,
                Sku = $"T-{Guid.NewGuid():N}",
                Price = price,
                StockQuantity = 5,
                CategoryId = categoryId
            });
            response.EnsureSuccessStatusCode();
        }

        private static async Task CreateSupplierAsync(HttpClient admin, string name, bool isActive)
        {
            var response = await admin.PostAsJsonAsync("/Suppliers", new
            {
                Name = name,
                Email = $"{Guid.NewGuid():N}@test.local",
                DefaultCurrencyId = 1,
                IsActive = isActive
            });
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Get_Products_SortByPrice_WorksInBothDirections()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>(
                "/ProductCategories?onlyEnabled=true");
            var categoryId = categories!.Items[0].Id;
            var prefix = NewPrefix();

            // Created in a mixed order, so the result can't be "sorted" by accident (e.g. by Id).
            await CreateProductAsync(admin, categoryId, $"{prefix} B", 30m);
            await CreateProductAsync(admin, categoryId, $"{prefix} C", 10m);
            await CreateProductAsync(admin, categoryId, $"{prefix} A", 20m);

            // Act
            var asc = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
                $"/Products?search={prefix}&sortBy=price&sortDirection=asc");
            // Upper case on purpose: column and direction are case-insensitive.
            var desc = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
                $"/Products?search={prefix}&sortBy=Price&sortDirection=DESC");

            // Assert
            Assert.Equal(new[] { 10m, 20m, 30m }, asc!.Items.Select(x => x.Price).ToArray());
            Assert.Equal(new[] { 30m, 20m, 10m }, desc!.Items.Select(x => x.Price).ToArray());
        }

        [Fact]
        public async Task Get_Suppliers_SortByNameDesc_WorksWithPagingAndFilter()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            await CreateSupplierAsync(admin, $"{prefix} B", isActive: true);
            await CreateSupplierAsync(admin, $"{prefix} D", isActive: false); // removed by the isActive filter
            await CreateSupplierAsync(admin, $"{prefix} A", isActive: true);
            await CreateSupplierAsync(admin, $"{prefix} C", isActive: true);

            var url = $"/Suppliers?search={prefix}&isActive=true&sortBy=name&sortDirection=desc&paging.pageSize=2";

            // Act
            var page1 = await admin.GetFromJsonAsync<PageResult<ListSuppliersQueryDto>>(url + "&paging.page=1");
            var page2 = await admin.GetFromJsonAsync<PageResult<ListSuppliersQueryDto>>(url + "&paging.page=2");

            // Assert
            // Sorting happens before paging: page 1 starts from the end of the alphabet (C), not from A.
            Assert.Equal(new[] { $"{prefix} C", $"{prefix} B" }, page1!.Items.Select(x => x.Name).ToArray());
            Assert.Equal(new[] { $"{prefix} A" }, page2!.Items.Select(x => x.Name).ToArray());
            Assert.Equal(3, page1.TotalItems); // D is inactive, so the filter removed it
        }

        [Fact]
        public async Task Get_Suppliers_WithoutSortBy_SortsByNameAscending()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            await CreateSupplierAsync(admin, $"{prefix} B", isActive: true);
            await CreateSupplierAsync(admin, $"{prefix} A", isActive: true);

            // Act
            var list = await admin.GetFromJsonAsync<PageResult<ListSuppliersQueryDto>>($"/Suppliers?search={prefix}");

            // Assert
            Assert.Equal(new[] { $"{prefix} A", $"{prefix} B" }, list!.Items.Select(x => x.Name).ToArray());
        }

        [Theory]
        [InlineData("/Products?sortBy=abc", "sortBy")]
        [InlineData("/Products?sortDirection=up", "sortDirection")]
        [InlineData("/Suppliers?sortBy=phone", "sortBy")]
        [InlineData("/Suppliers?sortDirection=down", "sortDirection")]
        public async Task Get_List_UnknownSortColumnOrDirection_ReturnsBadRequest(string url, string field)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await admin.GetAsync(url);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal(field, Assert.Single(error!.Errors!).Field);
        }
    }
}