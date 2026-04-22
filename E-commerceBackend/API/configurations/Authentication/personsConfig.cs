using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities;
using API.Entities.tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
    public class personsConfig : IEntityTypeConfiguration<Persons>
    {
       void IEntityTypeConfiguration<Persons>.Configure(EntityTypeBuilder<Persons> builder)
        {
           builder.HasKey(p => p.Id);

            builder.Property(p => p.UserName)
                .IsRequired();

            builder.Property(p => p.Email)
                .IsRequired();
                // .HasMaxLength(200)

            builder.HasIndex(p => p.Email)
                .IsUnique();

            builder.Property(p => p.Role)
                .IsRequired()
                .HasDefaultValue("User")
                .HasMaxLength(50);

            builder.Property(p => p.ProfileImageUrl)
                // .HasMaxLength(500)
                ;

            // Relationship with ProfileImages
            builder.HasMany(p => p.ProfileImages)
                .WithOne(pi => pi.Person)
                .HasForeignKey(pi => pi.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
    
        }
    }
}