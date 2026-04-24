using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities.Product
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal NewPrice { get; set; }
        public decimal OldPrice{ get; set; }
        public IEnumerable<Image> Images { get; set; } = null!;
        public int CategoryID { get; set; }
        public Category Category { set; get; } = null!;
        public IEnumerable<Review> Reviews { get; private set; } = null!;
    }
}
