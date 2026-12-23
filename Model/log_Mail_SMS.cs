namespace Model
{
    public class log_Mail_SMS
    {
        public int Id { get; set; }
        public string LogType { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string MsgSubject { get; set; } = string.Empty;
        public string MsgBody { get; set; } = string.Empty;
        public int ApplicationId { get; set; }
        public string ApplicationFromStatus { get; set; } = string.Empty;
        public string ApplicationToStatus { get; set; } = string.Empty;
        public string ActionById { get; set; } = string.Empty;
        public DateTime LoggedDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
