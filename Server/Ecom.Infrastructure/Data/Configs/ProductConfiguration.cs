using Ecom.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ecom.Infrastructure.Data.Configs
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {

            builder.HasMany(p => p.Images)
                .WithOne()
                .HasForeignKey(fk => fk.ProductID);

            builder.HasMany(p => p.Reviews)
                .WithOne()
                .HasForeignKey(fk => fk.ProductId);

            builder.HasOne(p => p.Category)
                .WithOne()
                .HasForeignKey<Product>(fk => fk.CategoryID);


            builder.Property(p => p.Name).IsRequired();
            builder.Property(p => p.Description).IsRequired();
            builder.Property(p => p.NewPrice).HasColumnType("decimal(18,2)");
            builder.Property(p => p.OldPrice).HasColumnType("decimal(18,2)");
            //builder.HasData(
            //    new Product { ID = 1, Name = "test", Description = "test", CategoryID = 1, NewPrice = 12 }
            //);
        }
    }
}
