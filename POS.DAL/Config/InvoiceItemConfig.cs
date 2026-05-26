using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.DAL.Entities;

namespace POS.DAL.Config
{
    internal class InvoiceItemConfig : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("InvoiceItems");
            builder.HasKey(ii => ii.Id);
            builder.HasOne(ii => ii.Product)
                   .WithMany()
                   .HasForeignKey(ii => ii.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Invoice>()
                   .WithMany(x => x.Items)
                   .HasForeignKey(x => x.InvoiceId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Quantity)
                   .HasPrecision(18, 3);
            builder.Property(x => x.Price)
                   .HasPrecision(18, 2);
        }
    }
}
