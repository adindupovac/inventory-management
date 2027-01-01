using Market.Application.Modules.Inventory.PurchaseOrders.Commands.Cancel;
using Market.Application.Modules.Inventory.PurchaseOrders.Commands.Close;
using Market.Application.Modules.Inventory.PurchaseOrders.Commands.Create;
using Market.Application.Modules.Inventory.PurchaseOrders.Commands.CreateReceipt;
using Market.Application.Modules.Inventory.PurchaseOrders.Commands.Send;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetPdf;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.List;
using Market.Application.Modules.Inventory.PurchaseOrders.Queries.ListReceipts;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class PurchaseOrdersController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<int>> Create(CreatePurchaseOrderCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}/send")]
        public async Task Send(int id, CancellationToken ct)
        {
            await sender.Send(new SendPurchaseOrderCommand { Id = id }, ct);
        }

        [HttpPut("{id:int}/cancel")]
        public async Task Cancel(int id, CancellationToken ct)
        {
            await sender.Send(new CancelPurchaseOrderCommand { Id = id }, ct);
        }

        [HttpPut("{id:int}/close")]
        public async Task Close(int id, ClosePurchaseOrderCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
        }

        [HttpGet("{id:int}")]
        public Task<GetPurchaseOrderByIdQueryDto> GetById(int id, CancellationToken ct) =>
            sender.Send(new GetPurchaseOrderByIdQuery { Id = id }, ct);

        [HttpGet("{id:int}/pdf")]
        public async Task<FileContentResult> GetPdf(int id, CancellationToken ct)
        {
            var pdf = await sender.Send(new GetPurchaseOrderPdfQuery { Id = id }, ct);
            return File(pdf.Content, "application/pdf", pdf.FileName);
        }

        [HttpGet]
        public Task<PageResult<ListPurchaseOrdersQueryDto>> List([FromQuery] ListPurchaseOrdersQuery query, CancellationToken ct) =>
            sender.Send(query, ct);

        [HttpPost("{id:int}/receipts")]
        public async Task<ActionResult<int>> CreateReceipt(int id, CreatePurchaseOrderReceiptCommand command, CancellationToken ct)
        {
            command.PurchaseOrderId = id;
            int receiptId = await sender.Send(command, ct);

            return CreatedAtAction(nameof(ListReceipts), new { id }, new { id = receiptId });
        }

        [HttpGet("{id:int}/receipts")]
        public Task<List<ListPurchaseOrderReceiptsQueryDto>> ListReceipts(int id, CancellationToken ct) =>
            sender.Send(new ListPurchaseOrderReceiptsQuery { PurchaseOrderId = id }, ct);
    }
}