using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Address")]
	public class Address
	{
		[DataMember(Name = "IdListing", EmitDefaultValue = false)]
		[JsonProperty("IdListing")]
		public string IdListing { get; set; }

		[DataMember(Name = "Address1", EmitDefaultValue = false)]
		[JsonProperty("address1")]
		public string Address1 { get; set; }

		[DataMember(Name = "Address2", EmitDefaultValue = false)]
		[JsonProperty("address2")]
		public string Address2 { get; set; }

		[DataMember(Name = "Country", EmitDefaultValue = false)]
		[JsonProperty("country")]
		public string Country { get; set; }

		[DataMember(Name = "State", EmitDefaultValue = false)]
		[JsonProperty("state")]
		public string State { get; set; }

		[DataMember(Name = "City", EmitDefaultValue = false)]
		[JsonProperty("city")]
		public string City { get; set; }

		[DataMember(Name = "Zip", EmitDefaultValue = false)]
		[JsonProperty("zip")]
		public string Zip { get; set; }
	}
}
