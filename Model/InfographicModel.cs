using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class InfographicModel
    {
        public int InfographicId { get; set; }
        public string? NodeName { get; set; } = string.Empty;
        public string ChildNodeNames { get; set; } = string.Empty;
        public int ParentId { get; set; }
        public int ChildId { get; set; }
        public List<string>? SchemeIds { get; set; } = new List<string>();
        public bool IsLeafNode { get; set; }
        public bool IsParentasLeaf { get; set; }
        public string IsLeafnodeString { get; set; } = string.Empty;
        public bool IsFromGroup { get; set; }
        public string ParentNodeName { get; set; } = string.Empty;
        public string schemes { get; set; } = string.Empty;
        public bool IsSchemeNode { get; set; }
        public int SchemeId { get; set; }
        public List<SelectListItem> Nodes { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> schemeLists { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> isleafs { get; set; } = new List<SelectListItem>();

        public SchemeDetailModel? schemeDetail { get; set; }
    }
}
