namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Send
{
    public class SendPurchaseOrderCommandHandler(IAppDbContext db) : IRequestHandler<SendPurchaseOrderCommand>
    {
        public async Task Handle(SendPurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var purchaseOrder = await db.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.Id}) nije pronađen.");

            if (purchaseOrder.Status != PurchaseOrderStatusType.Draft)
                throw new MarketBusinessRuleException("purchaseOrder.status.invalidTransition",
                    $"Narudžba {purchaseOrder.ReferenceNumber} se ne može postlati jer je u statusu {purchaseOrder.Status}. " +
                    $"Poslati se može samo narudžba u statusu {PurchaseOrderStatusType.Draft}.");

            purchaseOrder.Status = PurchaseOrderStatusType.Sent;

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}