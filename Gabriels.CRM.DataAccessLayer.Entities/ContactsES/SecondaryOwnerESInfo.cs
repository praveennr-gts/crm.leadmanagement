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

		[JsonProperty("idAccountHierarchy")]
		public string IdAccountHierarchy { get; set; }

		[JsonProperty("assignmentType")]
		public string AssignmentType { get; set; }
	}
}