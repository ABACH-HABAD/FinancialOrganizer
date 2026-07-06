using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class IncomeSourceConfiguration : IEntityTypeConfiguration<IncomeSourceEntity>
{
    public void Configure(EntityTypeBuilder<IncomeSourceEntity> builder)
    {
        builder.HasKey(source => source.Id);

        builder.Property(source => source.Description)
        .IsRequired()
        .HasMaxLength(500);

        builder.HasIndex(source => source.Description)
        .IsUnique();

        builder.HasOne(source => source.Organization)
        .WithMany(organization => organization.IncomeSources)
        .HasForeignKey(source => source.OrganizationId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(source => source.Incomes)
        .WithOne(income => income.IncomeSource)
        .HasForeignKey(income => income.IncomeSourceId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}