using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.HasKey(product => product.Id);

        builder.HasOne(product => product.ProductType)
        .WithMany(type => type.Products)
        .HasForeignKey(product => product.ProductTypeId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(product => product.Store)
        .WithMany(store => store.Products)
        .HasForeignKey(product => product.StoreId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}