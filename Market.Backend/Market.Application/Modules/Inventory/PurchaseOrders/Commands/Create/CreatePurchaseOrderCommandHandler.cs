using System.Globalization;

namespace Market.Application.Modules.Inventory.PurchaseOrders.Commands.Create
{
    public class CreatePurchaseOrderCommandHandler(
        IAppDbContext db,
        IAppCurrentUser currentUser,
        ICurrencyConverter currencyConverter,
        TimeProvider timeProvider) : IRequestHandler<CreatePurchaseOrderCommand, int>
    {
        public async Task<int> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = currentUser.UserId
                ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

            var supplier = await db.Suppliers
                .Where(x => x.Id == request.SupplierId)
                .Select(x => new { x.Name, x.IsActive })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException($"Dobavljač (ID={request.SupplierId}) nije pronađen.");

            if (!supplier.IsActive)
                throw new MarketBusinessRuleException("purchaseOrder.supplier.inactive",
                    $"Dobavljač {supplier.Name} nije aktivan i ne može se odabrati za narudžbu.");

            var currency = await db.Currencies
                .Where(x => x.Id == request.CurrencyId)
                .Select(x => new { x.Code, x.IsEnabled })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new MarketNotFoundException($"Valuta (ID={request.CurrencyId}) nije pronađena.");

            if (!currency.IsEnabled)
                throw new MarketBusinessRuleException("purchaseOrder.currency.disabled", "Odabrana valuta nije omogućena.");

            var productIds = request.Items.Select(i => i.ProductId).ToList();

            var products = await db.Products
                .Where(x => productIds.Contains(x.Id))
                .Select(x => new { x.Id, x.Name, x.IsEnabled })
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            var items = new List<PurchaseOrderItemEntity>();

            foreach (var item in request.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    throw new MarketNotFoundException($"Proizvod (ID={item.ProductId}) nije pronađen.");

                if (!product.IsEnabled)
                    throw new MarketBusinessRuleException("purchaseOrder.product.disabled",
                        $"Proizvod {product.Name} je deaktiviran i ne može se naručiti.");

                items.Add(new PurchaseOrderItemEntity
                {
                    ProductId = item.ProductId,
                    QuantityOrdered = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.Quantity * item.UnitPrice
                });
            }

            var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
            var totalAmount = items.Sum(x => x.LineTotal);

            var baseCurrencyCode = await db.Currencies
                .Where(x => x.IsBase)
                .Select(x => x.Code)
                .FirstAsync(cancellationToken);

            var conversion = await currencyConverter.ConvertAsync(
                totalAmount, currency.Code, baseCurrencyCode, nowUtc, cancellationToken);

            var purchaseOrder = new PurchaseOrderEntity
            {
                ReferenceNumber = await GenerateReferenceNumberAsync(nowUtc, cancellationToken),
                SupplierId = request.SupplierId,
                Status = PurchaseOrderStatusType.Draft,
                CreatedByUserId = userId,
                OrderedAtUtc = nowUtc,
                ExpectedDeliveryDate = request.ExpectedDeliveryDate,
                CurrencyId = request.CurrencyId,
                ExchangeRateToBase = conversion.FromRateToBase,
                TotalAmount = totalAmount,
                TotalAmountBase = conversion.ConvertedAmount,
                Note = request.Note.TrimToNull(),
                Items = items
            };

            db.PurchaseOrders.Add(purchaseOrder);
            await db.SaveChangesAsync(cancellationToken);

            return purchaseOrder.Id;
        }

        /// <summary>
        /// Next number of the day, e.g. PO-06.12.2026-0001, PO-06.12.2026-0002...
        /// </summary>
        private async Task<string> GenerateReferenceNumberAsync(DateTime nowUtc, CancellationToken ct)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"PO-{nowUtc:dd.MM.yyyy}-");

            // Deleted orders count too: their numbers must not be used again.
            var lastNumber = await db.PurchaseOrders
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