using Ecom.Core.Entities;
using Ecom.Core.Entities.Order;
using Ecom.Core.Entities.Product;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Data
{
    public class AppDbContext: IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        
        public DbSet<Product> Products{ set; get; }
        public DbSet<Image> Images{ set; get; }
        public DbSet<Category> Categories{ set; get; }
        public DbSet<Review> Reviews{ set; get; }
        public DbSet<Order> Orders{ set; get; }
        public DbSet<DeliveryMethod> DeliveryMethods{ set; get; }
        public DbSet<OrderItem> OrderItems{ set; get; }
        public DbSet<ShippingAddress> ShippingAddresses{ set; get; }
        public DbSet<Address> Addresses{ set; get; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
    }
}
