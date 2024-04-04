using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.ApplicationService.Responses
{
    public class ProcessResultAuthentication
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}