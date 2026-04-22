using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
    public class UserProfileImagesConfig : IEntityTypeConfiguration<userProfileimages>
    {
        public void Configure(EntityTypeBuilder<userProfileimages> builder)
        {
             builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.ImageUrl)
                .IsRequired()
                // .HasMaxLength(500)
                ;

            builder.Property(pi => pi.CloudinaryPublicId)
                // .HasMaxLength(200)
                ;

            builder.Property(pi => pi.UploadedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}