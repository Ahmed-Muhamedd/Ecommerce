using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities.Product
{
    public class Category:BaseEntity<int>
    {
        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }
        public IEnumerable<Product> Products { get; private set; } = null!;
    }
}
