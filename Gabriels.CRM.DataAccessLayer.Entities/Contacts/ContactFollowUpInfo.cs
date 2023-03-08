using System;
using System.Collections.Generic;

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

		public int DaysNoAction { get; set; }

		public string ContactStatus { get; set; }

		public IEnumerable<string> Types { get; set; }
	}
}
