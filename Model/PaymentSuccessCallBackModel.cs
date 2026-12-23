namespace Model
{
    public class PaymentSuccessCallBackModel
    {
        public int ApplicationId { get; set; }
        public string RedirectString { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusString { get; set; } = string.Empty;
        public string bank_ref_no { get; set; } = string.Empty;
        public string tracking_id { get; set; } = string.Empty;
    }
}
