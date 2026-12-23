using TAHDCO.CustomeAttribute;

namespace Model
{
    public class ReportEducationalModel
    {

        [ExportProperty(propertyDisplayName: "SerialNo")]
        public int SerialNo { get; set; }
        public int Master_Id { get; set; }
        public string Scheme_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme_Name")]
        public string Scheme_Name { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;
        public string Application_Id { get; set; } = string.Empty;
        public string Sub_Application_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application_Status")]
        public string Application_Status { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Particulars")]
        public string Particulars { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_1_fees_Rs")]
        public string Year_1_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_1_Loan_Rs")]
        public string Year_1_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_2_fees_Rs")]
        public string Year_2_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_2_Loan_Rs")]
        public string Year_2_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_3_fees_Rs")]
        public string Year_3_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_3_Loan_Rs")]
        public string Year_3_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_4_fees_Rs")]
        public string Year_4_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_4_Loan_Rs")]
        public string Year_4_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_5_fees_Rs")]
        public string Year_5_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_5_Loan_Rs")]
        public string Year_5_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_6_fees_Rs")]
        public string Year_6_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Year_6_Loan_Rs")]


        public string Year_6_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_fees_Rs")]
        public string Total_fees_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_Loan_Rs")]
        public string Total_Loan_Rs { get; set; } = string.Empty;
    }
    public class ReportLoanInformationModel
    {

        [ExportProperty(propertyDisplayName: "SerialNo")]
        public int SerialNo { get; set; }
        public int Master_Id { get; set; }
        public string Scheme_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme_Name")]
        public string Scheme_Name { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;
        public string Application_Id { get; set; } = string.Empty;
        public string Sub_Application_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "IsParent")]
        public int IsParent { get; set; }

        [ExportProperty(propertyDisplayName: "Application_Status")]
        public string Application_Status { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Submitted_status_Date")]
        public string Submitted_status_Date { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Recovery_Status_Date")]
        public string Loan_Recovery_Status_Date { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Request")]
        public string Request { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Subsidy_Rs")]
        public string Subsidy_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Rs")]
        public string Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_Subsidy_Rs")]
        public string Total_Subsidy_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_Loan_Rs")]
        public string Total_Loan_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Recovery_Started")]
        public string Loan_Recovery_Started { get; set; } = string.Empty;
    }
    public class ReportLoanScheduleModel
    {

        [ExportProperty(propertyDisplayName: "Serial No")]
        public int SerialNo { get; set; }
        public int Master_Id { get; set; }
        public string Scheme_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme_Name")]
        public string Scheme_Name { get; set; } = string.Empty;
        public string Application_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application_Status")]
        public string Application_Status { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;
        public string Loan_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Sanctioned_Amount_Rs")]
        public string Loan_Sanctioned_Amount_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Subsidy_Amount_Rs")]
        public string Subsidy_Amount_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Amount_Rs")]
        public string Loan_Amount_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Interest_Percentage")]
        public string Interest_Percentage { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Tenure_Max")]
        public string Loan_Tenure_Max { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Payment_Tenure")]
        public string Loan_Payment_Tenure { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "EMI_Starts_From")]
        public string EMI_Starts_From { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Intervals")]
        public string Loan_Intervals { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Period")]
        public string Period { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Principal_Rs")]
        public string Principal_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Interest_Rs")]
        public string Interest_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_Payment_Rs")]
        public string Total_Payment_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Balance_Rs")]
        public string Balance_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Paid_date_and_time")]
        public string Paid_date_and_time { get; set; } = string.Empty;
    }
    public class ReportLoanRecoveryModel
    {

        [ExportProperty(propertyDisplayName: "Serial No")]
        public int SerialNo { get; set; }
        public int Master_Id { get; set; }
        public string Scheme_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Scheme_Name")]
        public string Scheme_Name { get; set; } = string.Empty;

        public string Application_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application_Status")]
        public string Application_Status { get; set; } = string.Empty;


        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;
        public string Loan_Id { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Amount_Rs")]
        public string Loan_Amount_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Interest_Percentage")]
        public string Interest_Percentage { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Payment_Tenure")]
        public string Loan_Payment_Tenure { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "EMI_Starts_From")]
        public string EMI_Starts_From { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan_Intervals")]
        public string Loan_Intervals { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Period")]
        public string Period { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Principal_Rs")]
        public string Principal_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Interest_Rs")]
        public string Interest_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total_Payment_Rs")]
        public string Total_Payment_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Mode_of_Payment")]
        public string Mode_of_Payment { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Paid_Amount_Rs")]
        public string Paid_Amount_Rs { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Paid_date_and_time")]
        public string Paid_date_and_time { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Balance_Rs")]
        public string Balance_Rs { get; set; } = string.Empty;
    }

    public class ReportEduLoanModel
    {
        public int Master_Id { get; set; }

        [ExportProperty(propertyDisplayName: "Particulars")]
        public string Particulars { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Created Date")]
        public DateTime CreatedDate { get; set; }

        [ExportProperty(propertyDisplayName: "Fees")]
        public decimal Fees { get; set; }

        [ExportProperty(propertyDisplayName: "Loan")]
        public decimal Loan { get; set; }
    }
    public class ReportForm3Model
    {
        [ExportProperty(propertyDisplayName: "S No")]
        public int SerialNo { get; set; }
        public int Id { get; set; }

        [ExportProperty(propertyDisplayName: "Scheme Name")]
        public string SchemeName { get; set; } = string.Empty;
        public string SchemeCode { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Number")]
        public string ApplicationNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Status")]
        public string ApplicationStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Name and Address")]
        public string NameAndAddress { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Trade Name")]
        public string NameOfTrade { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "TAHDCO Ref Number")]
        public string TAHDCORefNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Subsidy")]
        public string Subsidy { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Promotor Contribution")]
        public string PromotorContribution { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Bank Loan")]
        public string BankLoan { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total Utility Cost")]
        public string TotalUtilCost { get; set; } = string.Empty;
    }
    public class ReportUCModel
    {
        [ExportProperty(propertyDisplayName: "S No")]
        public int SerialNo { get; set; }
        public int Id { get; set; }

        [ExportProperty(propertyDisplayName: "Scheme Name")]
        public string SchemeName { get; set; } = string.Empty;

        public string SchemeCode { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Number")]
        public string ApplicationNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Status")]
        public string ApplicationStatus { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Application Submitted Date")]
        public string SubmittedDate { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Name and Address")]
        public string NameAndAddress { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Trade Name")]
        public string NameOfTrade { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "TAHDCO Ref Number")]
        public string NodalNumber { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Subsidy")]
        public string Subsidy { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Promotor Contribution")]
        public string PromotorContribution { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Bank Loan")]
        public string BankLoan { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Total Utility Cost")]
        public string TotalAmountReleased { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Date of Loan Sanction")]
        public string DateOfLoanSanction { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Date of Disbursement")]
        public string DateOfDisbursement { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Date of Asset Created")]
        public string DateOfAssetCreated { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Date of Asset Verified")]
        public string DateOfAssetVerified { get; set; } = string.Empty;

        [ExportProperty(propertyDisplayName: "Loan Account Number")]
        public string LoanAccountNumber { get; set; } = string.Empty;
    }
}
