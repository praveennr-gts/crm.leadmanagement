using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class BasePreferenceESInfo
	{
		[JsonProperty("idListing")]
		public string IdListing { get; set; }

		[JsonProperty("address1")]
		public string Address1 { get; set; }

		[JsonProperty("address2")]
		public string Address2 { get; set; }

		[JsonProperty("country")]
		public string Country { get; set; }

		[JsonProperty("state")]
		public string State { get; set; }

		[JsonProperty("city")]
		public string City { get; set; }

		[JsonProperty("zip")]
		public string Zip { get; set; }

		[JsonProperty("bedrooms", DefaultValueHandling = DefaultValueHandling.Include)]
		public int? Bedrooms { get; set; }

		[JsonProperty("bathrooms" , DefaultValueHandling = DefaultValueHandling.Include)]
		public int? Bathrooms { get; set; }

		[JsonProperty("price")]
		public DecimalIntervalESInfo Price { get; set; }


		[JsonProperty("idPreference")]
		public int IdPreference { get; set; }

		[JsonProperty("active")]
		public bool Active { get; set; }

		[JsonProperty("action")]
		public string Action { get; set; }


		[JsonProperty("budget")] 
		public decimal? Budget { get; set; }
	}
}