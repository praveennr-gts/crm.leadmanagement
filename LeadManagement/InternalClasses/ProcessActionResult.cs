using System;

namespace Gabriels.CRM.LeadManagement
{

    public class ProcessActionResult
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }
        public string Signature { get; set; }
        public string[] SerializedProperties { get; set; }
    }
}