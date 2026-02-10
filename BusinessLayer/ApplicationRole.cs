using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class ApplicationRole : IdentityRole 
    {
        // You can add additional properties or methods specific to your application's roles here
        public string RolePermissions { get; set; }
    }

}
