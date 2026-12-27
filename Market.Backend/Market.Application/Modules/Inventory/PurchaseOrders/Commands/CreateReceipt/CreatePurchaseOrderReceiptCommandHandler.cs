using System.Globalization;

namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.CreateReceipt
{
    public class CreatePurchaseOrderReceiptCommandHandler(
        IAppDbContext db,
        IAppCurrentUser currentUser,
        TimeProvider timeProvider) : IRequestHandler<CreatePurchaseOrderReceiptCommand, int>
    {
        public async Task<int> Handle(CreatePurchaseOrderReceiptCommand request, CancellationToken cancellationToken)
        {
            var userId = currentUser.UserId
                ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

            var purchaseOrder = await db.PurchaseOrders
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == request.PurchaseOrderId, cancellationToken)
                ?? throw new MarketNotFoundException($"Narudžba dobavljaču " +
                $"(ID={request.PurchaseOrderId}) nije pronađena.");

            if (purchaseOrder.Status is not (PurchaseOrderStatusType.Sent or PurchaseOrderStatusType.PartiallyReceived))
                throw new MarketBusinessRuleException("purchaseOrder.receipt.invalidStatus",
                    $"Prijem za narudžbu {purchaseOrder.ReferenceNumber} nije dozvoljeno jer je u statusu {purchaseOrder.Status}. " +
                    $"Roba se može primiti samo za narudžbu u statusu {PurchaseOrderStatusType.Sent} ili " +
                    $"{PurchaseOrderStatusType.PartiallyReceived}.");

            var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
            var receiptItems = new List<GoodsReceiptItemEntity>();

            foreach (var item in request.Items)
            {
                var orderItem = purchaseOrder.Items.FirstOrDefault(x => x.Id == item.PurchaseOrderItemId)
                    ?? throw new MarketNotFoundException($"Stavka (ID={item.PurchaseOrderItemId}) ne " +
                    $"postoji u narudžbi {purchaseOrder.ReferenceNumber}.");

                var product = orderItem.Product!;
                var remaining = orderItem.QuantityOrdered - orderItem.QuantityReceived;

                if (item.Quantity > remaining)
                    throw new MarketBusinessRuleException("purchaseOrder.receipt.quantityExceeded",
                        $"Za proizvod {product.Name} preostalo je za prijem {remaining}, a uneseno je " +
                        $"{item.Quantity}.");

                orderItem.QuantityReceived += item.Quantity;
                product.StockQuantity += item.Quantity;

                var receiptItem = new GoodsReceiptItemEntity
                {
                    PurchaseOrderItemId = orderItem.Id,
                    Quantity = item.Quantity
                };
                receiptItems.Add(receiptItem);

                db.StockMovements.Add(new StockMovementEntity
                {
                    ProductId = product.Id,
                    Type = StockMovementType.GoodsReceipt,
                    QuantityChange = item.Quantity,
                    QuantityAfter = product.StockQuantity,
                    OccurredAtUtc = nowUtc,
                    UserId = userId,
                    GoodsReceiptItem = receiptItem
                });
            }

            purchaseOrder.Status = purchaseOrder.Items.All(x => x.QuantityReceived == x.QuantityOrdered)
                ? PurchaseOrderStatusType.Received
                : PurchaseOrderStatusType.PartiallyReceived;

            var receipt = new GoodsReceiptEntity
            {
                ReferenceNumber = await GenerateReferenceNumberAsync(nowUtc, cancellationToken),
                PurchaseOrderId = purchaseOrder.Id,
                ReceivedAtUtc = nowUtc,
                ReceivedByUserId = userId,
                DeliveryNoteNumber = request.DeliveryNoteNumber.TrimToNull(),
                Note = request.Note.TrimToNull(),
                Items = receiptItems
            };

            db.GoodsReceipts.Add(receipt);

            await db.SaveChangesAsync(cancellationToken);
            return receipt.Id;
        }

        private async Task<string> GenerateReferenceNumberAsync(DateTime nowUtc, CancellationToken ct)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"GR-{nowUtc:dd.MM.yyyy}-");

            var lastNumber = await db.GoodsReceipts
                .IgnoreQueryFilters()
                .Where(x => x.ReferenceNumber.StartsWith(prefix))
                .OrderByDescending(x => x.Id)
                .Select(x => x.ReferenceNumber)
                .FirstOrDefaultAsync(ct);

            var next = lastNumber is null
                ? 1
                : int.Parse(lastNumber[prefix.Length..], CultureInfo.InvariantCulture) + 1;

            return $"{prefix}{next:D4}";
        }
    }
}