using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactFollowUpInfo
	{
		public int IdContact { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public DateTime LastActive { get; set; }

		public string LastActivity { get; set; }

		public string Comments { get; set; }

		public string Email { get; set; }

		public string Phone { get; set; }
	}
}
