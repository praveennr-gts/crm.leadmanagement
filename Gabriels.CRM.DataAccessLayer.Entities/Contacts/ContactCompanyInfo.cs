using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactCompanyInfo
	{
		public string Action { get; set; }
		public int? IdCompany { get; set; }
		public String Name { get; set; }
		public string EmployeeCount { get; set; }
	}
}
