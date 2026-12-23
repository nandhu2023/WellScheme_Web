namespace Model
{
    public class EmailLog
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string EmailName { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string ToEmail { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

    }
}
