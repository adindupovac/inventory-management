using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using Market.Application.Modules.Catalog.Products.Commands.Image.Upload;
using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Application.Modules.Catalog.Products.Queries.NameAvailability;
using Market.Application.Modules.Settings.AppSettings.Queries.Get;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests.ProductTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class ProductIntegrationTests
{
    // Smallest valid PNG: 1×1 transparent pixel.
    private static readonly byte[] OnePixelPng = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Creates a product as admin (in the first seeded category) and returns its id.
    /// </summary>
    private static async Task<int> CreateProductAsync(HttpClient adminClient, string name, bool isEnabled)
    {
        var categories = await adminClient.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>("/ProductCategories?onlyEnabled=true");

        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = name,
            Sku = $"T-{Guid.NewGuid():N}",
            Price = 10m,
            StockQuantity = 5,
            CategoryId = categories!.Items[0].Id,
            IsEnabled = isEnabled
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    [Fact]
    public async Task Get_Products_DisabledProduct_IsListedOnlyForAdmin()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anonymous = _factory.CreateClient();
        var name = $"Disabled {Guid.NewGuid():N}";
        var id = await CreateProductAsync(admin, name, isEnabled: false);

        // Act
        var adminList = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>($"/Products?search={name}");
        var anonymousList = await anonymous.GetFromJsonAsync<PageResult<ListProductsQueryDto>>($"/Products?search={name}");
        var anonymousGet = await anonymous.GetAsync($"/Products/{id}");

        // Assert
        Assert.Single(adminList!.Items);
        Assert.Empty(anonymousList!.Items);
        Assert.Equal(HttpStatusCode.NotFound, anonymousGet.StatusCode);
    }

    [Fact]
    public async Task Post_Product_DuplicateNameInDifferentCase_ShouldReturnConflict()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"Unique {Guid.NewGuid():N}";
        await CreateProductAsync(admin, name, isEnabled: true);

        // Act
        var available = await admin.GetFromJsonAsync<CheckProductNameAvailabilityQueryDto>(
            $"/Products/name-available?name={name.ToUpperInvariant()}");
        var response = await admin.PostAsJsonAsync("/Products", new { Name = name.ToUpperInvariant(), Sku = $"T-{Guid.NewGuid():N}", Price = 1m, CategoryId = 1 });

        // Assert
        // (the unique name needs the database, so the handler checks it: 409, not a field error from the validator)
        Assert.False(available!.Available);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal("entity.error", error!.Code);
        Assert.Equal("Proizvod sa ovim nazivom već postoji.", error.Message);
    }

    [Fact]
    public async Task Put_Product_NameOfAnotherProduct_ShouldReturnConflict_ButOwnNameIsAllowed()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var first = $"Prvi {Guid.NewGuid():N}";
        var second = $"Drugi {Guid.NewGuid():N}";
        await CreateProductAsync(admin, first, isEnabled: true);
        var secondId = await CreateProductAsync(admin, second, isEnabled: true);
        var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>("/ProductCategories?onlyEnabled=true");
        object Body(string name) => new { Name = name, Sku = $"T-{Guid.NewGuid():N}", Price = 10m, StockQuantity = 5, CategoryId = categories!.Items[0].Id, IsEnabled = true };

        // Act
        var duplicate = await admin.PutAsJsonAsync($"/Products/{secondId}", Body(first.ToUpperInvariant()));
        var ownName = await admin.PutAsJsonAsync($"/Products/{secondId}", Body(second));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.True(ownName.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Post_ProductImage_IsServedAnonymously_AndDeleted()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anonymous = _factory.CreateClient();
        var id = await CreateProductAsync(admin, $"Image {Guid.NewGuid():N}", isEnabled: true);

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(OnePixelPng);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(file, "file", "pixel.png");

        // Act
        var uploadResponse = await admin.PostAsync($"/Products/{id}/image", form);
        uploadResponse.EnsureSuccessStatusCode();
        var upload = await uploadResponse.Content.ReadFromJsonAsync<UploadProductImageCommandDto>();
        var servedImage = await anonymous.GetAsync(upload!.ImageUrl);
        var deleteResponse = await admin.DeleteAsync($"/Products/{id}/image");
        var afterDelete = await anonymous.GetAsync(upload.ImageUrl);

        // Assert
        Assert.StartsWith("/uploads/products/", upload.ImageUrl);
        Assert.EndsWith(".png", upload.ImageUrl);
        Assert.Equal(HttpStatusCode.OK, servedImage.StatusCode);
        Assert.Equal("image/png", servedImage.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task Post_ProductImage_WrongSignature_ShouldReturnFieldErrorOnFile()
    {
        // Arrange: a PNG declared as JPEG
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateProductAsync(admin, $"Fake {Guid.NewGuid():N}", isEnabled: true);

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(OnePixelPng);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(file, "file", "pixel.jpg");

        // Act
        var response = await admin.PostAsync($"/Products/{id}/image", form);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal("file", Assert.Single(error!.Errors!).Field);
    }

    [Fact]
    public async Task Post_Product_DuplicateSkuInDifferentCase_ShouldReturnConflict()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>(
            "/ProductCategories?onlyEnabled=true");
        var sku = $"dup-{Guid.NewGuid():N}";
        object Body(string name, string sku) => new
        {
            Name = name,
            Sku = sku,
            Price = 10m,
            PurchasePrice = 8m,
            StockQuantity = 5,
            CategoryId = categories!.Items[0].Id
        };

        var first = await admin.PostAsJsonAsync("/Products", Body($"Sku A {Guid.NewGuid():N}", sku));
        first.EnsureSuccessStatusCode();

        // Act: another product with the same SKU in upper case
        var response = await admin.PostAsJsonAsync
            ("/Products", Body($"Sku B {Guid.NewGuid():N}", sku.ToUpperInvariant()));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal("Proizvod sa ovom šifrom već postoji.", error!.Message);
    }

    [Theory]
    [InlineData(-1, 10, "price")]
    [InlineData(10, -1, "purchasePrice")]
    public async Task Post_Product_NegativePrice_ShouldReturnFieldError
        (int price, int purchasePrice, string field)
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>(
            "/ProductCategories?onlyEnabled=true");

        // Act
        var response = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Negative {Guid.NewGuid():N}",
            Sku = $"T-{Guid.NewGuid():N}",
            Price = price,
            PurchasePrice = purchasePrice,
            StockQuantity = 5,
            CategoryId = categories!.Items[0].Id
        });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal(field, Assert.Single(error!.Errors!).Field);
    }

    [Fact]
    public async Task Get_Products_BelowMinStock_UsesOwnThresholdOrDefaultFromSettings()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var categories = await admin.GetFromJsonAsync<PageResult<ListProductCategoriesQueryDto>>(
            "/ProductCategories?onlyEnabled=true");
        var settings = await admin.GetFromJsonAsync<GetAppSettingsQueryDto>("/Settings");
        var defaultMin = settings!.DefaultMinStockLevel;
        var prefix = $"Min {Guid.NewGuid():N}";
        object Body(string suffix, int stock, int? min) => new
        {
            Name = $"{prefix} {suffix}",
            Sku = $"T-{Guid.NewGuid():N}",
            Price = 10m,
            StockQuantity = stock,
            MinStockLevel = min,
            CategoryId = categories!.Items[0].Id
        };

        (await admin.PostAsJsonAsync("/Products", Body("own-low", 2, 5))).EnsureSuccessStatusCode();
        (await admin.PostAsJsonAsync("/Products", Body("own-ok", 10, 5))).EnsureSuccessStatusCode();
        (await admin.PostAsJsonAsync("/Products", Body("default-low", defaultMin - 1, null))).EnsureSuccessStatusCode();
        (await admin.PostAsJsonAsync("/Products", Body("default-ok", defaultMin, null))).EnsureSuccessStatusCode();

        // Act
        var list = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
            $"/Products?belowMinStock=true&search={prefix}");

        // Assert
        Assert.Equal(
            new[] { $"{prefix} default-low", $"{prefix} own-low" },
            list!.Items.Select(x => x.Name).OrderBy(x => x).ToArray());

        var defaultLow = list.Items.Single(x => x.Name == $"{prefix} default-low");
        Assert.Null(defaultLow.MinStockLevel);
        Assert.Equal(defaultMin, defaultLow.EffectiveMinStockLevel);
        Assert.True(defaultLow.IsBelowMinStock);
    }
}