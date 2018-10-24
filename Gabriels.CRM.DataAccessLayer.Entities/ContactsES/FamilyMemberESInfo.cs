using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class FamilyMemberESInfo
	{	
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonIgnore]
		public int IdContactRelationshipType { get; set; }

		[JsonProperty("relationshipType")]
		public string RelationshipType { get; set; }

		[JsonProperty("birthday")]
		public DateTime? Birthday { get; set; }

		[JsonProperty("notes")]
		public string Notes { get; set; }

		[JsonProperty("idConvertedContact")]
		public int? IdConvertedContact { get; set; }
	}
}