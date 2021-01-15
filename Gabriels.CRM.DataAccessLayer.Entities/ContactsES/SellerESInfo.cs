using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class SellerESInfo
	{
		[JsonProperty("listingPreferences")]
		public List<ListingPreferenceESInfo> ListingPreferences;

		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }


		public SellerESInfo() => ListingPreferences = new List<ListingPreferenceESInfo>();

		public SellerESInfo(string idListing, string address1, string city, string state, string country, string zip,
			int? bedrooms, int? bathrooms, DecimalIntervalESInfo price) : this()
			=> ListingPreferences.Add(new ListingPreferenceESInfo
			{
				IdListing = idListing,
				Address1 = address1,
				City = city,
				State = state,
				Country = country,
				Zip = zip,
				Bedrooms = bedrooms,
				Bathrooms = bathrooms,
				Price = price
			});
	}
}