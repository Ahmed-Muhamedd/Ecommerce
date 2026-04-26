using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities.Order
{
    public class Order: BaseEntity<int>
    {
        //public string PaymentIntentId { set; get; } = null!;

        public string BuyeEmail { set; get; } = null!;
        public int BuyerID { set; get; }
        public decimal SubTotal { get; set; }
        public DateTime OrderDate { set; get; } = DateTime.UtcNow;
        public int ShippingAddressID { set; get; }

        public ShippingAddress ShippingAddress { set; get; } = null!;
        public int DeliveryMethodID { set; get; }
        public DeliveryMethod DeliveryMethod { set; get; } = null!;
        public IEnumerable<OrderItem> OrderItems { set; get; } = null!;
        public Status Status { set; get; } = Status.Pending;
        public decimal GetTotal()
        {
            return SubTotal + DeliveryMethod.Price;
        }
    }
}
