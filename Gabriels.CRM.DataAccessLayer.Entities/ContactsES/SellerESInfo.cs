using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class SellerESInfo
	{
		[JsonProperty("listingPreference")]
		public List<BasePreferenceESInfo> ListingPreference;

		public SellerESInfo() => ListingPreference = new List<BasePreferenceESInfo>();

		public SellerESInfo(string idListing, string address1, string city, string state, string country, string zip,
			int? bedrooms, int? bathrooms, DecimalIntervalESInfo price) : this()
			=> ListingPreference.Add(new BasePreferenceESInfo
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