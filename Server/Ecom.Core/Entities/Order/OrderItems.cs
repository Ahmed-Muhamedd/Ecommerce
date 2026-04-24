namespace Ecom.Core.Entities.Order
{
    public class OrderItem
    {
        public int ProductItemID { set; get; }
        public string MainImage { set; get; } = null!;
        public string ProductName { get; set; } = null!;
        public decimal Price { set; get; }
        public int Quantity { set; get; }
    }
}