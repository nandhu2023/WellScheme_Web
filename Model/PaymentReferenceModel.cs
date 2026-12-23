using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class PaymentReference
    {
        public string UserId { get; set; }
        public string Password { get; set; }
        public string OprCode { get; set; }
        public string UniqueId { get; set; }
        public string REQID { get; set; }
        public string ServiceID { get; set; }
        public string DepartmentID { get; set; }
        public string CentreCode { get; set; }
        public string CentreType { get; set; }
        public string Checksum { get; set; }
    }

    public class DepartmentPaymentUpdate
    {
        public string RequestID { get; set; }
        public string UserId { get; set; }
        public string OprCode { get; set; }
        public string UniqueID { get; set; }
        public string Service { get; set; }
        public string ServiceCode { get; set; }
        public string PaidAmount { get; set; }
        public string UserCharge { get; set; }
        public string ApplicationReferenceNo { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContactNo { get; set; }
        public string CenterType { get; set; }
        public string Checksum { get; set; } // This will be generated before sending
    }
    public class DepartPaymentUpdateRef
    {
        public string ApplicationReferenceNo { get; set; }
        public string TYPE { get; set; }
        public string OprCode { get; set; }
        public string PaidAmount { get; set; }
        public string UserCharge { get; set; }
        public string TRANNO { get; set; }
        public string PayMode { get; set; }
    }

}
