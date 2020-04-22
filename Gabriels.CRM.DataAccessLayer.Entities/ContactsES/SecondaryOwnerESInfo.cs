using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class SecondaryOwnerESInfo
	{
		[JsonProperty("idAppUser")]
		public int IdAppUser { get; set; }

		[JsonProperty("idAgent")]
		public string IdAgent { get; set; }

		[JsonProperty("idAccount")]
		public int IdAccount { get; set; }

		[JsonProperty("idAccountGroup")]
		public int IdAccountGroup { get; set; }

		[JsonProperty("accountHierarchy")]
		public string AccountHierarchy { get; set; }

		[JsonProperty("assignmentType")]
		public string AssignmentType { get; set; }

		[JsonProperty("dateAssigned")]
		public DateTime DateAssigned { get; set; }
	}
}