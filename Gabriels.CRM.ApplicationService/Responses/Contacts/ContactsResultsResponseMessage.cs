using System.Collections.Generic;
using Gabriels.CRM.ApplicationService.Models.Contacts;

namespace Gabriels.CRM.ApplicationService.Responses.Contacts
{
	public class ContactsResultsResponseMessage
	{
		public bool SuccessStatus { get; set; }
		public string Message { get; set; }
		public List<Contact> Data { get; set; }
		public int RetrievedContacts { get; set; }
		public long TotalContacts { get; set; }
		public string ScrollId { get; set; }
	}
}
