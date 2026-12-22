namespace Market.Application.Modules.Inventory.PurchaseOrders.Queries.GetById
{
    public class GetPurchaseOrderByIdQuery : IRequest<GetPurchaseOrderByIdQueryDto>
    {
        public int Id { get; set; }
    }
}