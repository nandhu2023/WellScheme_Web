using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SchemeForm3Model
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public int ApplicationId { get; set; }
        [DisplayName("Name & Address of the Applicant")]
        public string NameAndAddress { get; set; } = string.Empty;
        [DisplayName("Name of Trade")]
        public string NameOfTrade { get; set; } = string.Empty;
        [Display(Name = nameof(BrandLabels.RefNo), ResourceType = typeof(BrandLabels))]
        public string TAHDCORefNumber { get; set; } = string.Empty;
        [DisplayName("Subsidy (Rs.)")]
        public decimal Subsidy { get; set; }
        [DisplayName("Prom. Cont. (Rs.)")]
        public decimal PromotorContribution { get; set; }
        [DisplayName("Bank Loan (Rs.)")]
        public decimal BankLoan { get; set; }
        [DisplayName("Total Unit Cost (Rs.)")]
        public decimal TotalUtilCost { get; set; }



        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
