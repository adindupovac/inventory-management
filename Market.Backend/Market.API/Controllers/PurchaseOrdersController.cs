using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class PurchaseOrdersController(ISender sender) : ControllerBase
    {
        [HttpGet("{id:int}")]
        public Task<GetPurchaseOrderByIdQueryDto> GetById(int id, CancellationToken ct) =>
            sender.Send(new GetPurchaseOrderByIdQuery { Id = id }, ct);
    }
}