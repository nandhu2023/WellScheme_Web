using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SchemeSubsidyConfigurationModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public int CommunityId { get; set; }
        public decimal SubsidyCost { get; set; }
        [Range(1, 100)]
        public decimal SubsidyPercentage { get; set; }
        public string SchemeName { get; set; } = string.Empty;
        public string CommunityName { get; set; } = string.Empty;
        public int savedBy { get; set; }
    }
}
