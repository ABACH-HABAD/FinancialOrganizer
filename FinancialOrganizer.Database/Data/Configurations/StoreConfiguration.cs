using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class StoreConfiguration : IEntityTypeConfiguration<StoreEntity>
{
    public void Configure(EntityTypeBuilder<StoreEntity> builder)
    {
        builder.HasKey(store => store.Id);

        builder.Property(store => store.Address)
        .HasMaxLength(200);

        builder.HasOne(store => store.Organization)
        .WithMany(organization => organization.Stores)
        .HasForeignKey(store => store.OrganizationId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(store => store.Region)
        .WithMany(region => region.Stores)
        .HasForeignKey(store => store.RegionId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(store => store.Products)
        .WithOne(product => product.Store)
        .HasForeignKey(product => product.StoreId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}