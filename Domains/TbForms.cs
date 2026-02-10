using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains
{
    public class TbForms
    {
        [Key]
        public int FormID { get; set; }
        public string FormName { get; set; } = null!;
        public string ControllerName{ get; set; }       
    }
}
