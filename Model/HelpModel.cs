using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class HelpModel
    {
        public string VideoFileName { get; set; } = string.Empty;
        public List<string>? DocumentList { get; set; }
    }
}
