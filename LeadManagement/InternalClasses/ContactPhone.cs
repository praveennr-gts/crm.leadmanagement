using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactPhoneType
    {
        public int IdPhoneType { get; set; }
        public String Name { get; set; }
        

        public ContactPhoneType(DataRow Record)
        {
            IdPhoneType = Convert.ToInt32(Record["IdPhoneType"]);
            Name = Convert.ToString(Record["Name"]);
           
        }
    }
    public class ContactPhone
    {
        public int IdContactPhone { get; set; }
        public int IdContact { get; set; }
        public int IdPhoneType { get; set; }
        public string Phone { get; set; }
        public bool Verified { get; set; }
        public bool Primary { get; set; }

        public ContactPhone(DataRow Record)
        {
            IdContactPhone = Convert.ToInt32(Record["IdContactPhone"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            IdPhoneType = Convert.ToInt16(Record["IdPhoneType"]);
            Phone = Convert.ToString(Record["Phone"]);
            Verified = Convert.ToBoolean(Record["Verified"]);
            Primary = Convert.ToBoolean(Record["Primary"]);
        }
    }



}