using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class SmsTemplate
    {
        #region Fields and Properties

        public string SmsTemplateBody { get; set; }
        public string SmsTemplateName { get; set; }
        public int IdSmsTemplate { get; set; }

        #endregion
        public SmsTemplate()
        {
        }
        public SmsTemplate(DataRow Record)
        {
            IdSmsTemplate = Convert.ToInt32(Record["IdSmsTemplate"]);
            SmsTemplateName = Convert.ToString(Record["SmsTemplateName"]);
            SmsTemplateBody = Convert.ToString(Record["SmsTemplateBody"]);


        }
    }
    
}


