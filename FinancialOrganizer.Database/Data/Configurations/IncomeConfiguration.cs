using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class IncomeConfiguration : IEntityTypeConfiguration<IncomeEntity>
{
    public void Configure(EntityTypeBuilder<IncomeEntity> builder)
    {
        builder.HasKey(income => income.Id);

        builder.Property(income => income.Price)
        .IsRequired()
        .HasPrecision(18, 2);

        builder.Property(income => income.Time)
        .IsRequired();

        builder.HasOne(income => income.PaymentType)
        .WithMany(type => type.Incomes)
        .HasForeignKey(income => income.PaymentTypeId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(income => income.IncomeSource)
        .WithMany(source => source.Incomes)
        .HasForeignKey(income => income.IncomeSourceId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}