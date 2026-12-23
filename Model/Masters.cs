using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Master
{
    public class DistrictModel
    {
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
    }

    public class TalukModel
    {
        public int TalukId { get; set; }
        public string TalukName { get; set; }
        public int DistrictId { get; set; }
    }

}
