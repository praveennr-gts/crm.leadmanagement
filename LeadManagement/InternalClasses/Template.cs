using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class Template
    {
        public int IdEmailTemplate { get; set; }
        public string Name { get; set; }
        public string DefaultCC { get; set; }
        public string DefaultBCC { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public int IdTriggerEvent { get; set; }
        public string Active { get; set; }
        public string DateModified { get; set; }
        //public int IdEmailTemplateType { get; set; }

        public Template(DataRow Record)
        {
            IdEmailTemplate = Convert.ToInt32(Record["IdEmailTemplate"]);
            Name = Convert.ToString(Record["Name"]);
            DefaultCC = Convert.ToString(Record["DefaultCC"]);
            DefaultBCC = Convert.ToString(Record["DefaultBCC"]);
            Body = Convert.ToString(Record["Body"]);
            IdTriggerEvent = Convert.ToInt32(Record["IdTriggerEvent"]);
            Subject = Convert.ToString(Record["Subject"]);
            Active = Convert.ToString(Record["Active"]);
            DateModified = Convert.ToString(Record["DateModified"]);
            //IdEmailTemplateType = Convert.ToInt32(Record["IdEmailTemplateType"]);
        }
      
    }
}