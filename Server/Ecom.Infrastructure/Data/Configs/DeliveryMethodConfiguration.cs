using Ecom.Core.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ecom.Infrastructure.Data.Configs
{
    internal class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property(p => p.DeliveryTime).IsRequired();
            builder.Property(p => p.Description).IsRequired();
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();
            builder.HasData(new DeliveryMethod()
            {
                ID = 1,
                DeliveryTime = "Only a week",
                Description = "The fast delivery",
                Name = "DHL",
                Price = 15
            });
        }
    }
}
