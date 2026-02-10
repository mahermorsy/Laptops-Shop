using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains
{
    public class TbPermissions
    {
        [Key]
        public int PermissionID { get; set; }
        public string PermissionName { get; set; }
        public string ActionName { get; set; }

        //public int RoleID { get; set; }
        //public int FormID { get; set; }
        //public bool CanView { get; set; }
        //public bool CanEdit { get; set; }
        //public bool CanDelete { get; set; }
        //public bool CanUpdate { get; set; } 
    }
}
