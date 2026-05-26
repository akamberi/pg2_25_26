using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.DAL.Entities;

namespace POS.DAL.Config
{

    internal class InvoiceConfig : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");
            builder.HasKey(i => i.Id);
            builder.Property(x => x.CreatedOn)
                   .HasDefaultValueSql("GETUTCDATE()");
            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(i => i.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Vendor)
                   .WithMany()
                   .HasForeignKey(i => i.VendorId)
                   .OnDelete(DeleteBehavior.Restrict);
            //builder.HasMany(i => i.Items)
            //       .WithOne()
            //       .HasForeignKey(ii => ii.InvoiceId)
            //       .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.TotalAmount)
                   .HasPrecision(18, 2);
        }
    }
}
