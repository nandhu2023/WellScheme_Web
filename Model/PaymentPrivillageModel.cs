namespace Model
{
    public class PaymentPrivillageModel
    {
        public bool IsAutoKickOffLoan { get; set; }
        public bool CanMakePayment { get; set; }
        public int StatusId { get; set; }
        public string StatusCode { get; set; } = string.Empty;
    }
}
