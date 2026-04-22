using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
    public class PendingPasswordChangeConfig : IEntityTypeConfiguration<PendingPasswordChange>
    {
         public void Configure(EntityTypeBuilder<PendingPasswordChange> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Email)
                .IsRequired()
                // .HasMaxLength(200)
                ;

            builder.Property(p => p.Token)
                .IsRequired()
                // .HasMaxLength(10)
                ;

            builder.HasIndex(p => p.Token);

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}