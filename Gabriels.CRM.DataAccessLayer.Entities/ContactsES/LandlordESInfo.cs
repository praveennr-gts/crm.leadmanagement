using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class LandlordESInfo
	{
		[JsonProperty("listingPreferences")]
		public List<ListingPreferenceESInfo> ListingPreferences;

		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }


		public LandlordESInfo() => ListingPreferences = new List<ListingPreferenceESInfo>();
	}
}