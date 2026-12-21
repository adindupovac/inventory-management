using Market.Application.Modules.Inventory.SupplierProducts.Commands.Create;
using Market.Application.Modules.Inventory.SupplierProducts.Commands.Delete;
using Market.Application.Modules.Inventory.SupplierProducts.Commands.Update;
using Market.Application.Modules.Inventory.SupplierProducts.Queries.ListBySupplier;
using Market.Application.Modules.Inventory.Suppliers.Commands.Create;
using Market.Application.Modules.Inventory.Suppliers.Commands.Delete;
using Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Delete;
using Market.Application.Modules.Inventory.Suppliers.Commands.Logo.Upload;
using Market.Application.Modules.Inventory.Suppliers.Commands.Update;
using Market.Application.Modules.Inventory.Suppliers.Queries.GetById;
using Market.Application.Modules.Inventory.Suppliers.Queries.List;
using Market.Application.Modules.Inventory.Suppliers.Queries.Lookup;
using Market.Shared.Options;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class SuppliersController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateSupplierCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:int}")]
        public async Task<GetSupplierByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var category = await sender.Send(new GetSupplierByIdQuery { Id = id }, ct);
            return category;
        }

        [HttpGet]
        public Task<PageResult<ListSuppliersQueryDto>> List([FromQuery] ListSuppliersQuery query, CancellationToken ct) => sender.Send(query, ct);

        [HttpGet("lookup")]
        public Task<List<SupplierLookupQueryDto>> Lookup([FromQuery] SupplierLookupQuery query, CancellationToken ct) => sender.Send(query, ct);

        [HttpPut("{id:int}")]
        public async Task Update(int id, UpdateSupplierCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
        }

        [HttpDelete("{id:int}")]
        public async Task Delete(int id, CancellationToken ct) => await sender.Send(new DeleteSupplierCommand { Id = id }, ct);

        private const long MaxLogoRequestSizeBytes =
            SupplierLogoOptions.AbsoluteMaxFileSizeBytes + 64 * 1024;

        [HttpPost("{id:int}/logo")]
        [RequestSizeLimit(MaxLogoRequestSizeBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxLogoRequestSizeBytes)]
        public async Task<UploadSupplierLogoCommandDto> UploadLogo(int id, IFormFile? file, CancellationToken ct)
        {
            var command = new UploadSupplierLogoCommand
            {
                Id = id,
                Content = file is null ? [] : await ReadAllBytesAsync(file, ct),
                ContentType = file?.ContentType ?? string.Empty
            };
            return await sender.Send(command, ct);
        }

        [HttpDelete("{id:int}/logo")]
        public async Task DeleteLogo(int id, CancellationToken ct)
        {
            await sender.Send(new DeleteSupplierLogoCommand { Id = id }, ct);
        }

        [HttpGet("{supplierId:int}/products")]
        public Task<PageResult<ListSupplierProductsQueryDto>> ListProducts(int supplierId, [FromQuery] string? search, [FromQuery] PageRequest paging, CancellationToken ct)
        {
            // The query is built here so SupplierId can only come from the route
            // (with [FromQuery] ListSupplierProductsQuery, Swagger would also show ?supplierId=).
            var query = new ListSupplierProductsQuery { SupplierId = supplierId, Search = search, Paging = paging };
            return sender.Send(query, ct);
        }

        [HttpPost("{supplierId:int}/products")]
        public async Task<ActionResult<int>> AddProduct(int supplierId, CreateSupplierProductCommand command, CancellationToken ct)
        {
            command.SupplierId = supplierId;
            int id = await sender.Send(command, ct);

            // There is no GET for a single supplier product,
            // so there is no URL for CreatedAtAction; return 201 with the new ID.
            return StatusCode(StatusCodes.Status201Created, new { id });
        }

        [HttpPut("{supplierId:int}/products/{id:int}")]
        public async Task UpdateProduct(int supplierId, int id, UpdateSupplierProductCommand command, CancellationToken ct)
        {
            command.SupplierId = supplierId;
            command.Id = id;
            await sender.Send(command, ct);
            // no return -> 204 No Content
        }

        [HttpDelete("{supplierId:int}/products/{id:int}")]
        public async Task RemoveProduct(int supplierId, int id, CancellationToken ct)
        {
            await sender.Send(new DeleteSupplierProductCommand { SupplierId = supplierId, Id = id }, ct);
            // no return -> 204 No Content
        }

        private static async Task<byte[]> ReadAllBytesAsync(IFormFile file, CancellationToken ct)
        {
            using var buffer = new MemoryStream();
            await file.CopyToAsync(buffer, ct);
            return buffer.ToArray();
        }
    }
}