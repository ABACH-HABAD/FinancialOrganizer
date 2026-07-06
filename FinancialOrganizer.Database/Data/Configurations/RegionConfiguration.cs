using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class RegionConfiguration : IEntityTypeConfiguration<RegionEntity>
{
    public void Configure(EntityTypeBuilder<RegionEntity> builder)
    {
        builder.HasKey(region => region.Id);

        builder.Property(region => region.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(region => region.Name)
        .IsUnique();

        builder.HasMany(region => region.Stores)
        .WithOne(store => store.Region)
        .HasForeignKey(store => store.RegionId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}