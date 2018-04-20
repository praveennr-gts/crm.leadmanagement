
using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactType
    {

        public int IdContactType { get; set; }
        public String Name { get; set; }
        public bool IsLeadType { get; set; }

        public ContactType(DataRow Record)
        {
            IdContactType = Convert.ToInt32(Record["IdContactType"]);
            Name = Convert.ToString(Record["Name"]);
            IsLeadType = Convert.ToBoolean(Record["IsLeadType"]);

        }
    }



}