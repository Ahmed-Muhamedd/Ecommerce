namespace Ecom.Core.Entities.Order
{
    public class ShippingAddress:BaseEntity<int>
    {
        public string FirstName { set; get; } = null!;
        public string LastName { set; get; } = null!;
        public string City { get; set; } = null!;
        public string ZipCode { set; get; } = null!;
        public string Street { set; get; } = null!;
        public string State { set; get; } = null!;
    }
}