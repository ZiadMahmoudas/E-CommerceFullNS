using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
    public class RefreshTokenConfig : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(rt => rt.Id);

            builder.Property(rt => rt.Token)
                .IsRequired()
                ;

            builder.HasIndex(rt => rt.Token)
                .IsUnique();

            builder.Property(rt => rt.Created)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(rt => rt.Persons)
                .WithMany()
                .HasForeignKey(rt => rt.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}