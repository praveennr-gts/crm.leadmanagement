using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class SellerESInfo
	{
		[JsonProperty("listingPreferences")]
		public List<BasePreferenceESInfo> ListingPreferences;

		public SellerESInfo() => ListingPreferences = new List<BasePreferenceESInfo>();

		public SellerESInfo(string idListing, string address1, string city, string state, string country, string zip,
			int? bedrooms, int? bathrooms, DecimalIntervalESInfo price) : this()
			=> ListingPreferences.Add(new BasePreferenceESInfo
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