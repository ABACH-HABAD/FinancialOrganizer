using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class ConsumptionTypeConfiguration : IEntityTypeConfiguration<ConsumptionTypeEntity>
{
    public void Configure(EntityTypeBuilder<ConsumptionTypeEntity> builder)
    {
        builder.HasKey(type => type.Id);

        builder.Property(type => type.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(type => type.Name)
        .IsUnique();
    }
}