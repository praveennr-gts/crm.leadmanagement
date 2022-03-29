using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "ListingPreference")]
	public class ListingPreference
	{
		[DataMember(Name = "IdListing", EmitDefaultValue = false)]
		[JsonProperty("idListing")]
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

		[DataMember(Name = "Bedrooms", EmitDefaultValue = false)]
		[JsonProperty("bedrooms", DefaultValueHandling = DefaultValueHandling.Include)]
		public int? Bedrooms { get; set; }

		[DataMember(Name = "Bathrooms", EmitDefaultValue = false)]
		[JsonProperty("bathrooms" , DefaultValueHandling = DefaultValueHandling.Include)]
		public int? Bathrooms { get; set; }

		[DataMember(Name = "Price", EmitDefaultValue = false)]
		[JsonProperty("price")]
		public DecimalInterval Price { get; set; }

		[DataMember(Name = "IdListingPreference", EmitDefaultValue = false)]
		[JsonProperty("idListingPreference")]
		public int IdListingPreference { get; set; }

		[DataMember(Name = "Active", EmitDefaultValue = false)]
		[JsonProperty("active")]
		public bool Active { get; set; }

		[DataMember(Name = "Action", EmitDefaultValue = false)]
		[JsonProperty("action")]
		public string Action { get; set; }
	}
}
