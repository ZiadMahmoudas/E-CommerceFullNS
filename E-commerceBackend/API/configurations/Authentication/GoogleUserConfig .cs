using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.persons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
     public class GoogleUserConfig : IEntityTypeConfiguration<GoogleUser>
    {
        public void Configure(EntityTypeBuilder<GoogleUser> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.GoogleId)
                .IsRequired()
                // .HasMaxLength(100)
                ;

            builder.HasIndex(g => g.GoogleId)
                .IsUnique();

            builder.Property(g => g.GoogleEmail)
                .IsRequired()
                // .HasMaxLength(200)
                ;

            builder.HasOne(g => g.Person)
                .WithMany()
                .HasForeignKey(g => g.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}