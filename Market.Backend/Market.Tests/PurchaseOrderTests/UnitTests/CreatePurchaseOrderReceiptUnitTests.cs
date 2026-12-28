using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Application.Modules.Inventory.PurchaseOrders.Commands.CreateReceipt;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Inventory;
using Microsoft.Extensions.Time.Testing;

namespace Market.Tests.PurchaseOrderTests.UnitTests
{
    public class CreatePurchaseOrderReceiptUnitTests
    {
        private const int UserId = 1;
        private const int OrderId = 1;

        // The order has two items: 20 pieces of product 1 and 10 pieces of product 2. Both products have 7 in stock.
        private const int FirstItemId = 1;

        private const int SecondItemId = 2;

        private readonly string _databaseName = Guid.NewGuid().ToString();
        private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));

        private DatabaseContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(_databaseName)
                .Options;

            return new DatabaseContext(options, _time);
        }

        private async Task AddOrderAsync(PurchaseOrderStatusType status = PurchaseOrderStatusType.Sent)
        {
            await using var db = CreateContext();

            db.Products.Add(new ProductEntity { Id = 1, Name = "Laptop", Sku = "LAP-001", StockQuantity = 7 });
            db.Products.Add(new ProductEntity { Id = 2, Name = "Monitor", Sku = "MON-001", StockQuantity = 7 });

            db.PurchaseOrders.Add(new PurchaseOrderEntity
            {
                Id = OrderId,
                ReferenceNumber = "PO-27.12.2026-0001",
                Status = status,
                Items = new List<PurchaseOrderItemEntity>
                {
                    new() { Id = FirstItemId, ProductId = 1, QuantityOrdered = 20 },
                    new() { Id = SecondItemId, ProductId = 2, QuantityOrdered = 10 }
                }
            });

            await db.SaveChangesAsync();
        }

        private async Task<int> ReceiveAsync(params (int ItemId, int Quantity)[] items)
        {
            await using var db = CreateContext();
            var handler = new CreatePurchaseOrderReceiptCommandHandler(db, new FakeCurrentUser(), _time);

            return await handler.Handle(new CreatePurchaseOrderReceiptCommand
            {
                PurchaseOrderId = OrderId,
                Items = items
                    .Select(x => new CreatePurchaseOrderReceiptCommandItem { PurchaseOrderItemId = x.ItemId, Quantity = x.Quantity })
                    .ToList()
            }, CancellationToken.None);
        }

        private async Task<PurchaseOrderStatusType> GetStatusAsync()
        {
            await using var db = CreateContext();
            return (await db.PurchaseOrders.SingleAsync()).Status;
        }

        [Fact]
        public async Task Handle_PartialReceipt_UpdatesStockAndWritesMovementForEachItem()
        {
            // Arrange
            await AddOrderAsync();

            // Act
            await ReceiveAsync((FirstItemId, 20), (SecondItemId, 5));

            // Assert
            await using var db = CreateContext();
            var order = await db.PurchaseOrders.Include(x => x.Items).SingleAsync();
            Assert.Equal(PurchaseOrderStatusType.PartiallyReceived, order.Status);
            Assert.Equal([20, 5], order.Items.OrderBy(x => x.Id).Select(x => x.QuantityReceived));

            var stock = await db.Products.OrderBy(x => x.Id).Select(x => x.StockQuantity).ToListAsync();
            Assert.Equal([27, 12], stock);

            var movements = await db.StockMovements.OrderBy(x => x.ProductId).ToListAsync();
            Assert.Equal([20, 5], movements.Select(x => x.QuantityChange));
            Assert.Equal([27, 12], movements.Select(x => x.QuantityAfter));
            Assert.All(movements, x =>
            {
                Assert.Equal(StockMovementType.GoodsReceipt, x.Type);
                Assert.Equal(UserId, x.UserId);
                Assert.NotNull(x.GoodsReceiptItemId);
            });
        }

        [Fact]
        public async Task Handle_OneItemAtATime_IsReceivedOnlyWhenAllItemsHaveArrived()
        {
            // Arrange
            await AddOrderAsync();

            // Act + Assert: the first item is complete, but the second has not arrived yet
            await ReceiveAsync((FirstItemId, 20));
            Assert.Equal(PurchaseOrderStatusType.PartiallyReceived, await GetStatusAsync());

            await ReceiveAsync((SecondItemId, 10));
            Assert.Equal(PurchaseOrderStatusType.Received, await GetStatusAsync());
        }

        [Fact]
        public async Task Handle_SecondItemOverRemaining_ThrowsAndSavesNothing()
        {
            // Arrange
            await AddOrderAsync();

            // Act: the first item is fine, the second has one piece too many
            await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
                ReceiveAsync((FirstItemId, 20), (SecondItemId, 11)));

            // Assert
            await using var db = CreateContext();
            Assert.All(await db.Products.ToListAsync(), x => Assert.Equal(7, x.StockQuantity));
            Assert.All(await db.PurchaseOrderItems.ToListAsync(), x => Assert.Equal(0, x.QuantityReceived));
            Assert.Equal(PurchaseOrderStatusType.Sent, await GetStatusAsync());
            Assert.Empty(await db.GoodsReceipts.ToListAsync());
            Assert.Empty(await db.StockMovements.ToListAsync());
        }

        [Theory]
        [InlineData(PurchaseOrderStatusType.Draft)]
        [InlineData(PurchaseOrderStatusType.Received)]
        [InlineData(PurchaseOrderStatusType.Closed)]
        [InlineData(PurchaseOrderStatusType.Cancelled)]
        public async Task Handle_OrderInWrongStatus_Throws(PurchaseOrderStatusType status)
        {
            // Arrange
            await AddOrderAsync(status);

            // Act + Assert
            await Assert.ThrowsAsync<MarketBusinessRuleException>(() => ReceiveAsync((FirstItemId, 1)));
        }

        [Fact]
        public async Task Handle_ReferenceNumber_SkipsDeletedReceiptAndRestartsNextDay()
        {
            // Arrange: the second receipt of the day is soft-deleted
            await AddOrderAsync();
            await ReceiveAsync((FirstItemId, 1));
            var deletedId = await ReceiveAsync((FirstItemId, 1));

            await using (var db = CreateContext())
            {
                db.GoodsReceipts.Remove(await db.GoodsReceipts.SingleAsync(x => x.Id == deletedId));
                await db.SaveChangesAsync();
            }

            // Act
            await ReceiveAsync((FirstItemId, 1));
            _time.Advance(TimeSpan.FromDays(1));
            await ReceiveAsync((FirstItemId, 1));

            // Assert: 0002 is not used again
            await using var context = CreateContext();
            var numbers = await context.GoodsReceipts.OrderBy(x => x.Id).Select(x => x.ReferenceNumber).ToListAsync();
            Assert.Equal(["GR-27.12.2026-0001", "GR-27.12.2026-0003", "GR-28.12.2026-0001"], numbers);
        }

        private sealed class FakeCurrentUser : IAppCurrentUser
        {
            public int? UserId => CreatePurchaseOrderReceiptUnitTests.UserId;
            public string? Email => "test@market.local";
            public bool IsAuthenticated => true;
            public bool IsAdmin => true;
            public bool IsManager => false;
            public bool IsEmployee => false;
        }
    }
}