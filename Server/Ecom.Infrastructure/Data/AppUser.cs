using Ecom.Core.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Data
{
    public class AppUser:IdentityUser
    {
        public string DisplayName { set; get; } = null!;
        public int AddressID { set; get; }
        public Address Address { set; get; } = null!;   
    }
}
