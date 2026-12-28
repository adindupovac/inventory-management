using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<OrderEntity> Orders { get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    DbSet<SupplierEntity> Suppliers { get; }
    DbSet<SupplierProductEntity> SupplierProducts { get; }
    DbSet<PurchaseOrderEntity> PurchaseOrders { get; }
    DbSet<PurchaseOrderItemEntity> PurchaseOrderItems { get; }
    DbSet<GoodsReceiptEntity> GoodsReceipts { get; }
    DbSet<GoodsReceiptItemEntity> GoodsReceiptItems { get; }
    DbSet<StockMovementEntity> StockMovements { get; }

    DbSet<AppSettingsEntity> AppSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}