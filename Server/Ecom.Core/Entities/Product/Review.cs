using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities.Product
{
    public class Review:BaseEntity<int>
    {
        public string? Comment { get; set; }
        public string UserId { get; set; } = null!;
        public string BuyerEmail { get; set; } = null!;
        public int ProductId { get; set; }
        public int Rating { get; set; }       
    }
}
