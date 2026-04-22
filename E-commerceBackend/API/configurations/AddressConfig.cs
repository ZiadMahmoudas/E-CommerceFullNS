using API.Entities.Address;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.StreetAddress)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Apartment)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.State)
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(a => a.ZipCode)
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(a => a.Country)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Egypt");

            builder.Property(a => a.IsDefault)
                .IsRequired()
                .HasDefaultValue(false);

            // ✅ REMOVED User navigation - keep it simple!

            // ✅ Indexes
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => new { a.UserId, a.IsDefault });
        }
    }
