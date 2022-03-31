using Newtonsoft.Json;
using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "FamilyMember")]
	public class FamilyMember
	{
		[DataMember(Name = "FirstName", EmitDefaultValue = false)]
		[JsonProperty("firstName")]
		public string FirstName { get; set; }

		[DataMember(Name = "LastName", EmitDefaultValue = false)]
		[JsonProperty("lastName")]
		public string LastName { get; set; }

		[JsonIgnore]
		public int IdContactRelationshipType { get; set; }

		[DataMember(Name = "RelationshipType", EmitDefaultValue = false)]
		[JsonProperty("relationshipType")]
		public string RelationshipType { get; set; }

		[DataMember(Name = "Birthday", EmitDefaultValue = false)]
		[JsonProperty("birthday")]
		public DateTime? Birthday { get; set; }

		[DataMember(Name = "Notes", EmitDefaultValue = false)]
		[JsonProperty("notes")]
		public string Notes { get; set; }

		[DataMember(Name = "IdConvertedContact", EmitDefaultValue = false)]
		[JsonProperty("idConvertedContact")]
		public int? IdConvertedContact { get; set; }

		[DataMember(Name = "Email", EmitDefaultValue = false)]
		[JsonProperty("email")]
		public string Email { get; set; }
	}
}
