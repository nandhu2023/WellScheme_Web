using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class InfographicSchemeIdModel
    {
        public int Id { get; set; }
        public int? ParentNodeId { get; set; }
        public bool IsLeaf { get; set; }
        public string? Schemes { get; set; }
        public bool IsFromGroup { get; set; }
        public int GroupId { get; set; }
        public bool IsParentasLeaf { get; set; }

        public List<int>? SchemesIds { get; set; }
    }
}
