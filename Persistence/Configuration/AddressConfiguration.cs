using Domain.Aggregates.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Addresses");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                 .ValueGeneratedNever();

            builder
                .Property(c => c.CustomerId)
                .IsRequired();

            // ValueObjectها
            builder.OwnsOne(c => c.Street, b =>
            {
                b.Property(v => v.Value)
                 .HasColumnName("Street")
                 .HasMaxLength(100)
                 .IsRequired();
            });

            builder.OwnsOne(c => c.City, b =>
            {
                b.Property(v => v.Value)
                 .HasColumnName("City")
                 .HasMaxLength(50)
                 .IsRequired();
            });

            builder.OwnsOne(c => c.PostalCode, b =>
            {
                b.Property(v => v.Value)
                 .HasColumnName("PostalCode")
                 .HasMaxLength(20)
                 .IsRequired();
            });

            builder.OwnsOne(c => c.Country, b =>
            {
                b.Property(v => v.Value)
                 .HasColumnName("Country")
                 .HasMaxLength(50)
                 .IsRequired();
            });

            builder.Property<bool>(a => a.IsDeleted)
                   .HasDefaultValue(false)
                   .IsRequired();


        }
    }
}
