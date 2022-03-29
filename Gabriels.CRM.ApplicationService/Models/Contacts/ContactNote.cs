using Newtonsoft.Json;
using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Note")]
	public class ContactNote
	{
		[DataMember(Name = "Note", EmitDefaultValue = false)]
		[JsonProperty("note")]
		public string Note { get; set; }

		[DataMember(Name = "IdAppUserCreator", EmitDefaultValue = false)]
		[JsonProperty("idAppUserCreator")]
		public int? IdAppUserCreator { get; set; }

		[DataMember(Name = "DateCreated", EmitDefaultValue = false)]
		[JsonProperty("dateCreated")]
		public DateTime? DateCreated { get; set; }
	}
}
