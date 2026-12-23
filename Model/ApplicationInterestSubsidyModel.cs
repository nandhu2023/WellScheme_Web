using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ApplicationInterestSubsidyModel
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

        public int SI_Id { get; set; }
        public int SI_MasterId { get; set; }
        [DisplayName("Bank")]
        public string SI_Bank { get; set; } = string.Empty;
        public string SI_Bank_Text { get; set; } = string.Empty;
        [DisplayName("Branch")]
        public string SI_BankBranch { get; set; } = string.Empty;
        public string SI_BankBranch_Text { get; set; } = string.Empty;
        [DisplayName("IFSC")]
        public string SI_BankIFSC { get; set; } = string.Empty;
        [DisplayName("Account Number")]
        public string SI_BankAccountNumber { get; set; } = string.Empty;
        [DisplayName("Loan Outstanding Principal Amount")]
        public decimal SI_LoanOutstandingPrincipalAmount { get; set; }
        [DisplayName("Loan Interest Percentage")]
        public decimal SI_LoanInterestPercentage { get; set; }
        [DisplayName("Total Outstanding Interest Amount")]
        public decimal SI_TotalOutstandingInterestAmount { get; set; }
        [DisplayName("Interest Subsidy Percentage")]
        public decimal SI_InterestSubsidyPercentage { get; set; }
        [DisplayName("Final Subsidy Amount")]
        public decimal SI_FinalSubsidyAmount { get; set; }
        [DisplayName("Status")]
        public string SI_RecordStatus { get; set; } = string.Empty;
        public int SI_CreatedBy { get; set; }
        public DateTime SI_CreatedDate { get; set; }
        public int SI_Updatedby { get; set; }
        public DateTime SI_UpdatedDate { get; set; }

        public List<SelectListItem>? BankSelectList { get; set; }
        public List<SelectListItem>? BranchSelectList { get; set; }
        public List<SelectListItem>? StatusSelectList { get; set; }
    }
}
