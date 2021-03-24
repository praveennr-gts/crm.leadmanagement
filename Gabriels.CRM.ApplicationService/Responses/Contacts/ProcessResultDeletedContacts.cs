using System.Collections.Generic;

namespace Gabriels.CRM.ApplicationService.Responses.Contacts
{
	public class ProcessResultDeletedContacts
	{
		public bool SuccessStatus { get; set; }
		public string Message { get; set; }
		public List<int> Data { get; set; }
		public int RetrievedContacts { get; set; }
		public long TotalContacts { get; set; }
	}
}
