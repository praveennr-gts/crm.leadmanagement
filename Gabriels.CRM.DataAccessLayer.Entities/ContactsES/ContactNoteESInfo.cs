using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ContactNoteESInfo
	{
		[JsonProperty("note")]
		public string Note { get; set; }

		[JsonProperty("idAppUserCreator")]
		public int? IdAppUserCreator { get; set; }

		[JsonProperty("dateCreated")]
		public DateTime? DateCreated { get; set; }
	}
}