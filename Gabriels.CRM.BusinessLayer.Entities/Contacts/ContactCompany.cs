using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactCompany
	{
		public string Action { get; set; }
		public int IdCompany { get; set; }
		public String CompanyName { get; set; }
		public int? EmployeeCount { get; set; }
	}
}
