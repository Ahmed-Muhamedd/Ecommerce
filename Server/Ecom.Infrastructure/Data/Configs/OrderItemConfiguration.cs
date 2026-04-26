using Ecom.Core.Entities.Order;
using Ecom.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ecom.Infrastructure.Data.Configs
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.HasOne<Product>()
                .WithMany()
                .HasForeignKey(fk => fk.ProductD);

            builder.HasOne<Order>()
                .WithMany()
                .HasForeignKey(fk => fk.OrderID);

            builder.Property(p => p.MainImage).IsRequired();
            builder.Property(p => p.ProductName).IsRequired();
        }
    }
}
