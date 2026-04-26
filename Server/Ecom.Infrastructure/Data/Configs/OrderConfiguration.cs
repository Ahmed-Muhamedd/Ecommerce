using Ecom.Core.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ecom.Infrastructure.Data.Configs
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        { 
            builder.HasMany(x => x.OrderItems)
                    .WithOne()
                    .HasForeignKey(fk => fk.OrderID)    
                    .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ShippingAddress)
                 .WithOne()
                 .HasForeignKey<Order>(fk => fk.ShippingAddressID);

            builder.HasOne(rel => rel.DeliveryMethod)
                .WithOne()
                .HasForeignKey<Order>(fk => fk.DeliveryMethodID);

            builder.Property(x => x.Status).HasConversion(o => o.ToString(),
                o => (Status)Enum.Parse(typeof(Status), o));

            builder.Property(p => p.SubTotal).HasColumnType("decimal(18,2)");
        }
    }
}
