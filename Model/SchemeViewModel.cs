namespace Model
{
    public class SchemeViewModel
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
        public string DateString { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public bool CanView { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanApprove { get; set; }
        public bool CanDelete { get; set; }
        public bool CanMakePayment { get; set; }

        public int LoanId { get; set; }
        public int SerialNo { get; set; }

        public bool IsExpired { get; set; }


        public string ActionString { get; set; } = null!;

        public bool IsBulkApproval { get; set; }
        public int IsBulkApprovedBy { get; set; }
        public string IsBulkApprovedByName { get; set; } = string.Empty;
        public DateTime IsBulkApprovedDate { get; set; }
        public string IsBulkApprovedDateString { get; set; } = string.Empty;
        public DateTime SubmittedDate { get; set; }
        public string SubmittedDateString { get; set; } = string.Empty;
        public string ApprovalType { get; set; } = string.Empty;
    }

    public class ApplicationListModel
    {
        public int RecordId { get; set; }
        public string RecordNumber { get; set; } = null!;
        public int SchemeId { get; set; }
        public string? DistrictName { get; set; }
        public string Scheme { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string Mobile { get; set; } = null!;
        public string AlternateMobile { get; set; } = null!;
        public DateTime Date { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public bool IsExpired { get; set; }
    }

    public class DocumentListModel
    {
        public string OriginalFileName { get; set; } = null!;
        public string SavedFileName { get; set; } = null!;
    }
    }
