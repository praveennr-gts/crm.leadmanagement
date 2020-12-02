using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class LandlordESInfo
	{
		[JsonProperty("listingPreferences")]
		public List<BasePreferenceESInfo> ListingPreferences;

		public LandlordESInfo() => ListingPreferences = new List<BasePreferenceESInfo>();
	}
}