using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class UserAddressEntityConfiguration : IEntityTypeConfiguration<UserAddress>
{
  public void Configure(EntityTypeBuilder<UserAddress> builder)
  {
    builder.ToTable("users_addresses", "identity");
    builder.HasKey(ua => ua.Id);

    builder.Property(ua => ua.Street).HasColumnName("address_street").HasMaxLength(500).IsRequired();
    builder.Property(ua => ua.Number).HasColumnName("address_number").HasMaxLength(500).IsRequired();
    builder.Property(ua => ua.Neighborhood).HasColumnName("address_neighborhood").HasMaxLength(500).IsRequired();
    builder.Property(ua => ua.City).HasColumnName("address_city").HasMaxLength(100).IsRequired();
    builder.Property(ua => ua.ZipCode).HasColumnName("address_zipcode").HasMaxLength(8).IsRequired();
    builder.Property(x => x.IsPrimary).HasColumnName("address_is_primary").HasDefaultValue(true).IsRequired();
    builder.Property(ua => ua.CreatedAt).HasColumnName("created_at").IsRequired();
    builder.Property(ua => ua.UpdatedAt).HasColumnName("update_at").IsRequired();

    builder.HasIndex(ua => ua.UserId).IsUnique();
  }
}
