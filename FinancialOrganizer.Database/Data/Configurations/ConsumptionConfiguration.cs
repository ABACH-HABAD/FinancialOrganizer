using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class ConsumptionConfiguration : IEntityTypeConfiguration<ConsumptionEntity>
{
    public void Configure(EntityTypeBuilder<ConsumptionEntity> builder)
    {
        builder.HasKey(consumption => consumption.Id);

        builder.Property(consumption => consumption.Price)
        .IsRequired()
        .HasPrecision(18, 2);

        builder.Property(consumption => consumption.Time)
        .IsRequired();

        builder.Property(consumption => consumption.Count)
        .IsRequired();

        builder.HasOne(consumption => consumption.PaymentType)
        .WithMany(type => type.Consumptions)
        .HasForeignKey(consumption => consumption.PaymentTypeId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(consumption => consumption.Product)
        .WithOne(product => product.Consumption)
        .HasForeignKey<ConsumptionEntity>(consumption => consumption.ProductId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(consumption => consumption.ConsumptionType)
        .WithMany(type => type.Consumptions)
        .HasForeignKey(consumption => consumption.ConsumptionTypeId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}