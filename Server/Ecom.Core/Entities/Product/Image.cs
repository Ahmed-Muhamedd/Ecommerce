using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities.Product
{
    public class Image:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public int ProductID { set; get; }

    }
}
