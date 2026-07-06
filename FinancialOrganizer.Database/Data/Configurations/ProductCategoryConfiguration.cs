using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ProductCategoryEntity> builder)
    {
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(category => category.Name)
        .IsUnique();

        builder.HasMany(category => category.ProductTypes)
        .WithOne(type => type.ProdcutCategory)
        .HasForeignKey(type => type.ProdcutCategoryId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}