using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactCompany
    {

        public int IdCompany { get; set; }
        public int IdWebsite  { get; set; }
        public String Name { get; set; }
        public int? EmployeeCount { get; set; }

        public ContactCompany(DataRow Record)
        {
            IdCompany = Convert.ToInt32(Record["IdCompany"]);
            IdWebsite = Convert.ToInt32(Record["IdWebsite"]);
            Name = Convert.ToString(Record["Name"]);
            int? EmployeeCount = Record.Field<int?>("EmployeeCount");

        }
    }



}