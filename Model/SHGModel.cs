using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class SHGModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        [DisplayName("Name of the SHG")]
        [Required(ErrorMessage = "Please enter Name of the SHG")]
        public string NameOftheSGH { get; set; } = string.Empty;
        [DisplayName("No of Members")]
        [Required(ErrorMessage = "Please enter No of Members")]
        public int NoOfMembers { get; set; }
        [DisplayName("Grade Certificate")]
        [Required(ErrorMessage = "Please enter Certification Grade")]
        public string CertificationGrade { get; set; } = string.Empty;
        [DisplayName("Date of Issue")]
        [Required(ErrorMessage = "Please enter Date of Issue")]
        public string DatetofIssue { get; set; } = string.Empty;
        [DisplayName("Bank Account Number")]
        [Required(ErrorMessage = "Please enter Bank Account Number")]
        public string BankAccountNumber { get; set; } = string.Empty;
        [DisplayName("Date of Opening of Bank Account")]
        [Required(ErrorMessage = "Please enter Date of Opening of Bank Account")]
        public string DateOFOpeningOfBankAccount { get; set; } = string.Empty;
        [DisplayName("Is Group Recommended?")]
        [Required(ErrorMessage = "Please enter Is Group Reccomended?")]
        public string IsGroupReccomended { get; set; } = string.Empty;
        [DisplayName("Activity  for Which Financial")]
        [Required(ErrorMessage = "Please enter Activity  for Which Financial")]
        public string AcitivityforWhichFinancial { get; set; } = string.Empty;


        [DisplayName("Skills Required to perform this Activity")]
        [Required(ErrorMessage = "Please enter Skills")]
        public string SkillRequirement { get; set; } = string.Empty;

        [DisplayName("1st Year")]
        [Required(ErrorMessage = "Please enter 1st Year")]
        public decimal Year1 { get; set; }

        [DisplayName("1st Year Net Profit")]
        [Required(ErrorMessage = "Please enter Net Profit")]
        public decimal Year1NetProfit { get; set; }

        [DisplayName("2nd Year")]
        [Required(ErrorMessage = "Please enter 2nd Year")]
        public decimal Year2 { get; set; }

        [DisplayName("2nd Year Net Profit")]
        [Required(ErrorMessage = "Please enter Net Profit")]
        public decimal Year2NetProfit { get; set; }

        [DisplayName("3rd Year")]
        [Required(ErrorMessage = "Please enter 1st Year")]
        public decimal Year3 { get; set; }

        [DisplayName("13rd Year Net Profit")]
        [Required(ErrorMessage = "Please enter Net Profit")]
        public decimal Year3NetProfit { get; set; }

        [DisplayName("Project Cost")]
        public decimal ProjectCost { get; set; }

        public List<SelectListItem> IsGroupReccomendedList { get; set; } = new List<SelectListItem>();
        public List<SGHMemberDetailsModel> SGHMemberDetailsList { get; set; } = null!;
    }

    public class SGHMemberDetailsModel
    {
        public int Id { get; set; }
        public int MasterId { get; set; }
        public int SGHId { get; set; }
        [DisplayName("First Name")]
        [Required(ErrorMessage = "Please enter First Name")]
        public string FirstName { get; set; } = string.Empty;
        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Please enter Last Name")]
        public string LastName { get; set; } = string.Empty;
        [DisplayName("Father Name")]
        [Required(ErrorMessage = "Please enter Father Name")]
        public string FathersName { get; set; } = string.Empty;
        [DisplayName("Date of Birth")]
        [Required(ErrorMessage = "Please enter Date of Birth")]
        public string DOB { get; set; } = string.Empty;

        public bool IsView { get; set; }

        public List<Scheme_DocumentDetails> SGHDetailsList { get; set; } = null!;
    }
}
