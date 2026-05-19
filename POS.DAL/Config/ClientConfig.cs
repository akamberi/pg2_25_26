using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.DAL.Entities;

namespace POS.DAL.Config
{
    internal class ClientConfig : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(x => x.PhoneNo)
                   .IsRequired()
                   .HasMaxLength(15);
            builder.HasIndex(x => x.PhoneNo)
                   .IsUnique();
            builder.Property(x => x.TotalSpent)
                   .HasPrecision(18, 2);
                   //.HasColumnType("decimal(18,2)");
        }
    }
}
