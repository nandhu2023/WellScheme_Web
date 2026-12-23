using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CallLetterPrintModel
    {
        public string ApplicationId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ApplicationUrl { get; set; } = string.Empty;
        public string ManagerName { get; set; } = string.Empty;
        public string ManagerEmail { get; set; } = string.Empty;
        public string ManagerContact { get; set; } = string.Empty;
        public string MeetingTimeFrom { get; set; } = string.Empty;
        public string MeetingTimeTo { get; set; } = string.Empty;
        public string MeetingDate { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
    }
}
