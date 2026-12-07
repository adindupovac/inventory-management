using Market.Application.Modules.Catalog.ProductCategories.Commands.Create;
using Market.Application.Modules.Catalog.ProductCategories.Commands.Delete;
using Market.Application.Modules.Catalog.ProductCategories.Commands.Update;
using Market.Application.Modules.Catalog.ProductCategories.Queries.GetById;
using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using Market.Application.Modules.Inventory.Suppliers.Commands.Create;
using Market.Application.Modules.Inventory.Suppliers.Commands.Delete;
using Market.Application.Modules.Inventory.Suppliers.Commands.Update;
using Market.Application.Modules.Inventory.Suppliers.Queries.GetById;
using Market.Application.Modules.Inventory.Suppliers.Queries.List;
using Market.Shared.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPut("{id:int}")]
        public async Task Update(int id, UpdateSupplierCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
        }

        [HttpDelete("{id:int}")]
        public async Task Delete(int id, CancellationToken ct) => await sender.Send(new DeleteSupplierCommand { Id = id }, ct);
    }
}