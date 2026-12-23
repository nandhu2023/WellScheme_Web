using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DistrictInfoModel
    {
        public int IsCorporationAvailable { get; set; }
        public int IsMunicipalityAvailable { get; set; }
        public int IsTownPanchayatAvailable { get; set; }

        public List<SelectListItem> LocalBodyList {  get; set; }
    }
}
