using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class LandlordESInfo
	{
		[JsonProperty("listingPreferences")]
		public List<ListingPreferenceESInfo> ListingPreferences;

		public LandlordESInfo() => ListingPreferences = new List<ListingPreferenceESInfo>();
	}
}