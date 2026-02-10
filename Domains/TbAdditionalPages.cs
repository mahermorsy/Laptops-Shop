using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains
{
    public class TbAdditionalPages
    {
        public int AdditionalPageId { get; set; }
        public string AdditionalPageTitle { get; set; } = null!;
        public string Decription { get; set; } = null!;
        public string MetaKeyWord { get; set; } = null!;
        public string MetaDecription { get; set; } = null!;
        public string Imagename { get; set; } = null!;
        public int CurrentState { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
