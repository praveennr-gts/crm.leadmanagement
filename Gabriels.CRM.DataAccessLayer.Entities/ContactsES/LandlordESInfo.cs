using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class LandlordESInfo
	{
		[JsonProperty("listingPreference")]
		public List<BasePreferenceESInfo> ListingPreference;

		public LandlordESInfo() => ListingPreference = new List<BasePreferenceESInfo>();
	}
}