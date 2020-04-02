using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactAssignmentInfo
	{
		public int IdContact { get; set; }
		public DateTime DateCreated { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string AgentName { get; set; }
		public DateTime DateAssigned { get; set; }
		public string Source { get; set; }
		public string InquiryInfo { get; set; }
		public DateTime LastActive { get; set; }
		public string ConsultantName { get; set; }
		public DateTime ConsultantDateAssigned { get; set; }
	}
}
