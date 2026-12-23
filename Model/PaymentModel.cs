namespace Model
{
    public class PaymentModel
    {
        public decimal Amount { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationNumber { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public DateTime? EMIDueDate { get; set; }
        public decimal PreviousEmiDues { get; set; }
        public decimal LoanEMI { get; set; }
        public decimal PreviousDue { get; set; }
        public decimal Penalty { get; set; }
        public decimal TotalDue { get; set; }
        public bool isBulkPayment { get; set; } = false;
        public string Type { get; set; } = string.Empty;
        public string DDNumber { get; set; } = string.Empty;
        public string DDSavedFileName { get; set; } = string.Empty;
        public string DDOriginalFileName { get; set; } = string.Empty;
        public string DDFileType { get; set; } = string.Empty;
    }

    public class PaymentConfigModel
    {
        public string PaymenyURL_Live { get; set; } = null!;
        public string PaymenyURL_Test { get; set; } = null!;
        public string WorkingKey { get; set; } = null!;
        public string AccessCode { get; set; } = null!;
        public string MerchantId { get; set; } = null!;
        public string RedirectURL { get; set; } = null!;
        public string CancelURL { get; set; } = null!;
        public string Currency { get; set; } = null!;
        public string StatusCheckURL { get; set; } = null!;
        public bool EnableTestMode { get; set; }
    }

    public class PaymentRequestContentModel
    {
        public string strEncRequest { get; set; } = null!;
        public string strAccessCode { get; set; } = null!;
        public string PaymentURL { get; set; } = null!;
    }

    public class PaymentResponseContentModel
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
    }

    public class PaymentStatusCheckPayloadModel
    {
        public string reference_no { get; set; } = string.Empty;
        public string order_no { get; set; } = string.Empty;
    }
}
