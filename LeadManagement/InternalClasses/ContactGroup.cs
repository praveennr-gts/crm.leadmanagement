using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactGroup
    {

        public int IdContactGroup { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public bool IsShared { get; set; }

        public ContactGroup(DataRow Record)
        {
            IdContactGroup = Convert.ToInt32(Record["IdContactGroup"]);
            Name = Convert.ToString(Record["Name"]);
            Description = Convert.ToString(Record["Description"]);
            IsShared = Convert.ToString(Record["IsShared"]) == "Y";
            if (IsShared)
                Name += " (SHARED)";
                

        }
    }

  

}