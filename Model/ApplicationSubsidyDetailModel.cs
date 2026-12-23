using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ApplicationSubsidyDetailModel
    {
        public int RecordId { get; set; }
        public string RecordNumber { get; set; } = null!;
        public int SchemeId { get; set; }
        public int ParentId { get; set; }
        public int DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public string Scheme { get; set; } = null!;
        public string SchemeCode { get; set; } = null!;
        public string SchemeTa { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string StatusTa { get; set; } = null!;
        public string StatusCode { get; set; } = null!;
        public DateTime Date { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public bool IsExpired { get; set; }

        public decimal Amount { get; set; }
        public decimal SubsidyAmount { get; set; }
        public decimal Finance_Total { get; set; }
        public decimal Finance_Loan { get; set; }
        public decimal Finance_PromotorsCost { get; set; }
        
    }
}
