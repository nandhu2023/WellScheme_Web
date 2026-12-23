namespace Model
{
    public class TempProcessModels
    {
    }
    public class PaymentTempValueModel
    {
        public int ApplicationId { get; set; }
        public string PaymentOrderIdTempLog { get; set; } = string.Empty;
        public string PaymentTempLog { get; set; } = string.Empty;
    }
}
