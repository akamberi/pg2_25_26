using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.DAL.Config
{
    internal class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.HasIndex(x => x.Name)
                   .IsUnique();
            builder.Property(x => x.Category)
                   .HasDefaultValue("Undefined")
                   .HasMaxLength(100);
            builder.Property(x => x.Price)
                   .HasColumnType("decimal(18,2)");
            builder.Property(x => x.Stock)
                   .HasPrecision(18, 3);
        }
    }
}
