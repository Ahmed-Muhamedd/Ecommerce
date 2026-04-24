namespace Ecom.Core.Entities.Order
{
    public class DeliveryMethod:BaseEntity<int>
    {

        public string Name { get; set; } = null!;
        public decimal Price { set; get; }
        public string DeliveryTime { get; set; } = null!;
        public string Description { get; set; } = null !;
    }
}