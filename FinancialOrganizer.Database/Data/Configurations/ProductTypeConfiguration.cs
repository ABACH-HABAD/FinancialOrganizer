using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class ProductTypeConfiguration : IEntityTypeConfiguration<ProductTypeEntity>
{
    public void Configure(EntityTypeBuilder<ProductTypeEntity> builder)
    {
        builder.HasKey(type => type.Id);

        builder.Property(type => type.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(type => type.Name)
        .IsUnique();

        builder.HasOne(type => type.ProdcutCategory)
        .WithMany(categoty => categoty.ProductTypes)
        .HasForeignKey(type => type.ProdcutCategoryId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(type => type.Products)
        .WithOne(product => product.ProductType)
        .HasForeignKey(product => product.ProductTypeId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}