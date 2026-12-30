namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Close
{
    public class ClosePurchaseOrderCommandHandler(IAppDbContext db,
        TimeProvider timeProvider) : IRequestHandler<ClosePurchaseOrderCommand>
    {
        public async Task Handle(ClosePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var purchaseOrder = await db.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.Id}) nije pronađena.");

            if (purchaseOrder.Status != PurchaseOrderStatusType.PartiallyReceived)
                throw new MarketBusinessRuleException("purchaseOrder.status.invalidTransition",
                    $"Narudžba {purchaseOrder.ReferenceNumber} se ne može zatvoriti jer je u statusu {purchaseOrder.Status}. " +
                    $"Zatvoriti se može samo narudžba u statusu {PurchaseOrderStatusType.PartiallyReceived}.");

            purchaseOrder.Status = PurchaseOrderStatusType.Closed;
            purchaseOrder.ClosedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
            purchaseOrder.CloseReason = request.Reason.Trim();

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}