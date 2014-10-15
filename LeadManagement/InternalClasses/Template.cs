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
        public string DateModified { get; set; }
        public string IsShared { get; set; }
      
        public Template(DataRow Record)
        {
            IdEmailTemplate = Convert.ToInt32(Record["IdEmailTemplate"]);
            Name = Convert.ToString(Record["Name"]);
            DefaultCC = Convert.ToString(Record["DefaultCC"]);
            DefaultBCC = Convert.ToString(Record["DefaultBCC"]);
            Body = Convert.ToString(Record["Body"]);
            Subject = Convert.ToString(Record["Subject"]);
            DateModified = Convert.ToString(Record["DateModified"]);
            IsShared = Convert.ToString(Record["IsShared"]);
        }
      
    }
}