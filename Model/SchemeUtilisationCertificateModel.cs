using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SchemeUtilisationCertificateModel
    {
        public int Id { get; set; }
        public int SchemeId { get; set; }
        public int ApplicationId { get; set; }
        [DisplayName("Name & Address of the Applicant")]
        public string NameAndAddress { get; set; } = string.Empty;
        [DisplayName("Name of Trade")]
        public string NameOfTrade { get; set; } = string.Empty;
        [DisplayName("Nodal. No")]
        public string NodalNumber { get; set; } = string.Empty;
        [DisplayName("Subsidy (Rs.)")]
        public decimal Subsidy { get; set; }
        [DisplayName("Prom. Cont. (Rs.)")]
        public decimal PromotorContribution { get; set; }
        [DisplayName("Bank Loan (Rs.)")]
        public decimal BankLoan { get; set; }
        [DisplayName("Total Amount Released (Rs.)")]
        public decimal TotalAmountReleased { get; set; }
        [DisplayName("Date of Loan Sanction")]
        public DateTime DateOfLoanSanction { get; set; } = DateTime.Now;
        [DisplayName("Date of Disbursement")]
        public DateTime DateOfDisbursement { get; set; } = DateTime.Now;
        [DisplayName("Date of Asset Created")]
        public DateTime DateOfAssetCreated { get; set; } = DateTime.Now;
        [DisplayName("Date of Asset Verified")]
        public DateTime DateOfAssetVerified { get; set; } = DateTime.Now;
        [DisplayName("Loan Account Number")]
        public string LoanAccountNumber { get; set; } = string.Empty;



        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Updatedby { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Deletedby { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
