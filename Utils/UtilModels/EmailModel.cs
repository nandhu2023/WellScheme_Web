using Utils.Interface;

namespace Utils.UtilModels
{
    public class EmailModel : IMailConfig
    {
        public string Body { get; set; }
        public string Subject { get; set; }
        public bool IsBodyHtml { get; set; }
        public IEnumerable<string> To { get; set; }
        public IEnumerable<string> CC { get; set; }
        public IEnumerable<string> BCC { get; set; }
        public IDictionary<string, string> BodyPlaceHolders { get; set; }
        public IDictionary<string, string> SubjectPlaceHolders { get; set; }
    }
}
