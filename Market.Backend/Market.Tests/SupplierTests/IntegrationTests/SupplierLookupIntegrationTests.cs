using Market.Application.Modules.Inventory.Suppliers.Queries.Lookup;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Market.Tests.SupplierTests.IntegrationTests
{
    [Collection(IntegrationTestCollection.Name)]
    public class SupplierLookupIntegrationTests
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public SupplierLookupIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        /// <summary>Short unique text, so each test sees only the suppliers it created.</summary>
        private static string NewPrefix() => $"Look{Guid.NewGuid().ToString("N")[..8]}";

        private static async Task<int> CreateSupplierAsync(HttpClient admin, string name, bool isActive = true)
        {
            var response = await admin.PostAsJsonAsync("/Suppliers", new
            {
                Name = name,
                Email = $"{Guid.NewGuid():N}@test.local",
                DefaultCurrencyId = 1,
                IsActive = isActive
            });
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            return body.GetProperty("id").GetInt32();
        }

        private static async Task<List<SupplierLookupQueryDto>> LookupAsync(HttpClient admin, string term)
        {
            var result = await admin.GetFromJsonAsync<List<SupplierLookupQueryDto>>(
                $"/Suppliers/lookup?term={Uri.EscapeDataString(term)}");
            return result!;
        }

        [Fact]
        public async Task Lookup_ReturnsOnlyActiveSuppliersWhoseNameContainsTerm()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            var activeId = await CreateSupplierAsync(admin, $"{prefix} Aktivni");
            await CreateSupplierAsync(admin, $"{prefix} Neaktivni", isActive: false);
            await CreateSupplierAsync(admin, $"Drugi {Guid.NewGuid():N}"); // doesn't contain the term

            // Act
            var result = await LookupAsync(admin, prefix);

            // Assert
            var supplier = Assert.Single(result);
            Assert.Equal(activeId, supplier.Id);
            Assert.Equal($"{prefix} Aktivni", supplier.Name);
        }

        [Fact]
        public async Task Lookup_IsCaseInsensitive_AndNamesStartingWithTermComeFirst()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            // "A ..." is first alphabetically, but only "{prefix} Z" STARTS with the term.
            await CreateSupplierAsync(admin, $"A {prefix}");
            await CreateSupplierAsync(admin, $"{prefix} Z");

            // Act
            var result = await LookupAsync(admin, prefix.ToUpper());

            // Assert
            Assert.Equal(new[] { $"{prefix} Z", $"A {prefix}" }, result.Select(x => x.Name).ToArray());
        }

        [Fact]
        public async Task Lookup_ReturnsAtMostMaxResults()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            for (var i = 1; i <= SupplierLookupQuery.MaxResults + 2; i++)
                await CreateSupplierAsync(admin, $"{prefix} {i:D2}");

            // Act
            var result = await LookupAsync(admin, prefix);

            // Assert
            Assert.Equal(SupplierLookupQuery.MaxResults, result.Count);
            // Sorted by name, so the first 10 of 12 are returned: 01 ... 10.
            Assert.Equal($"{prefix} 01", result[0].Name);
            Assert.Equal($"{prefix} 10", result[^1].Name);
        }

        [Fact]
        public async Task Lookup_DoesNotReturnDeletedSupplier()
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();
            var prefix = NewPrefix();

            var id = await CreateSupplierAsync(admin, $"{prefix} Obrisani");
            (await admin.DeleteAsync($"/Suppliers/{id}")).EnsureSuccessStatusCode();

            // Act
            var result = await LookupAsync(admin, prefix);

            // Assert
            Assert.Empty(result);
        }

        [Theory]
        [InlineData("/Suppliers/lookup")]
        [InlineData("/Suppliers/lookup?term=")]
        [InlineData("/Suppliers/lookup?term=b")]
        [InlineData("/Suppliers/lookup?term=%20b%20")]
        public async Task Lookup_TermShorterThanMinLength_ReturnsBadRequest(string url)
        {
            // Arrange
            var admin = await _factory.GetAuthenticatedClientAsync();

            // Act
            var response = await admin.GetAsync(url);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
            Assert.Equal("term", Assert.Single(error!.Errors!).Field);
        }
    }
}