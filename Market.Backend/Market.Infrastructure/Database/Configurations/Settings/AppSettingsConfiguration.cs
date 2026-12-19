using Market.Domain.Entities.Settings;

namespace Market.Infrastructure.Database.Configurations.Settings
{
    public class AppSettingsConfiguration : IEntityTypeConfiguration<AppSettingsEntity>
    {
        public void Configure(EntityTypeBuilder<AppSettingsEntity> builder)
        {
            builder.ToTable("AppSettings", t => t.HasCheckConstraint("CK_AppSettings_SingleRow", $"[Id] = {AppSettingsEntity.SingletonId}"));

            builder.Property(x => x.CompanyName)
                .IsRequired()
                .HasMaxLength(AppSettingsEntity.Constraints.CompanyNameMaxLength);

            builder.Property(x => x.CompanyAddress)
                .HasMaxLength(AppSettingsEntity.Constraints.CompanyAddressMaxLength);

            builder.Property(x => x.CompanyTaxNumber)
                .HasMaxLength(AppSettingsEntity.Constraints.CompanyTaxNumberMaxLength);

            builder.HasOne(x => x.DefaultSaleCurrency)
                .WithMany()
                .HasForeignKey(x => x.DefaultSaleCurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ModifiedByUser)
                .WithMany()
                .HasForeignKey(x => x.ModifiedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}