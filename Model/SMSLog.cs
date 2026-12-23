namespace Model
{
    public class SMSLog
    {
        public int Id { get; set; }
        public string SMSName { get; set; } = string.Empty;
        public string SMSCode { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
