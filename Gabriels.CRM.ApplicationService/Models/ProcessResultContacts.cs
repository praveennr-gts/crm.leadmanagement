using System.Collections.Generic;
using Gabriels.CRM.ApplicationService.Models.ContactsApi;

namespace Gabriels.CRM.ApplicationService.Models
{
	public class ProcessResultContacts
	{
		public bool SuccessStatus { get; set; }
		public string Message { get; set; }
		public List<Contact> Data { get; set; }
		public int RetrievedContacts { get; set; }
		public long TotalContacts { get; set; }
		public string ScrollId { get; set; }
	}

	public class ProcessResultDeletedContacts
	{
		public bool SuccessStatus { get; set; }
		public string Message { get; set; }
		public List<int> Data { get; set; }
		public int RetrievedContacts { get; set; }
		public long TotalContacts { get; set; }
	}
}
