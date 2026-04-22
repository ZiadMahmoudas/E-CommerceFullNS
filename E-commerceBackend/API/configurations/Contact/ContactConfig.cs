
using API.Entities.Contact;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
 public class ContactConfig : IEntityTypeConfiguration<Contact>
    {
        void IEntityTypeConfiguration<Contact>.Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.ToTable("Contact", schema: "Cont");
            builder.HasKey(c => c.Id)
                   .HasName("FK_ID_Contact");
        builder.Property(c => c.Name)
               .IsRequired();



            builder.Property(c => c.Email)
                   .IsRequired();


        builder.Property(c => c.Message)
               .IsRequired();

        }
    }
}