using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Configurations;

internal class OrganizationConfiguration : IEntityTypeConfiguration<OrganizationEntity>
{
    public void Configure(EntityTypeBuilder<OrganizationEntity> builder)
    {
        builder.HasKey(organization => organization.Id);

        builder.Property(organization => organization.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(organization => organization.Description)
        .HasMaxLength(500);

        builder.HasIndex(organization => organization.Name)
        .IsUnique();

        builder.HasMany(organization => organization.Stores)
        .WithOne(store => store.Organization)
        .HasForeignKey(store => store.OrganizationId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(origanization => origanization.IncomeSources)
        .WithOne(source => source.Organization)
        .HasForeignKey(source => source.OrganizationId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}