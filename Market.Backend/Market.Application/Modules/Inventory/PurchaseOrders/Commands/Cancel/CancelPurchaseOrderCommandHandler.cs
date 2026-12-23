namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Cancel
{
    public class CancelPurchaseOrderCommandHandler(IAppDbContext db) : IRequestHandler<CancelPurchaseOrderCommand>
    {
        public async Task Handle(CancelPurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var purchaseOrder = await db.PurchaseOrders
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču (ID={request.Id}) nije pronađena.");

            if (purchaseOrder.Status is not (PurchaseOrderStatusType.Draft or PurchaseOrderStatusType.Sent))
                throw new MarketBusinessRuleException("purchaseOrder.status.invalidTransition",
                    $"Narudžba {purchaseOrder.ReferenceNumber} se ne može otkazati jer je u statusu {purchaseOrder.Status}. " +
                    $"Otkazati se može samo narudžba u statusu {PurchaseOrderStatusType.Draft} ili {PurchaseOrderStatusType.Sent}."
                );

            purchaseOrder.Status = PurchaseOrderStatusType.Cancelled;

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}