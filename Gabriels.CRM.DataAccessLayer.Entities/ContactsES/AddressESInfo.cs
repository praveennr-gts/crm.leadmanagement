using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class AddressESInfo
	{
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

		[JsonProperty("IdListing", NullValueHandling = NullValueHandling.Ignore)]
		public string IdListing { get; set; }
	}
}