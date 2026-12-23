using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DomainSubDomainModel
    {
        public int DomainId { get; set; }
        public string DomainName { get; set; } = string.Empty;
        public int SubDomainId { get; set; }
        public string SubDomainName { get; set; } = string.Empty;
    }
}
