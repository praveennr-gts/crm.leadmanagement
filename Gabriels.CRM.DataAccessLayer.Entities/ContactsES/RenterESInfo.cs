using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class RenterESInfo
	{
		[JsonProperty("listingPreferences")] 
		public List<ListingPreferenceESInfo> ListingPreferences;

		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		[JsonProperty("levelOfInterest")]
		public string LevelOfInterest { get; set; }


		public RenterESInfo() => ListingPreferences = new List<ListingPreferenceESInfo>();
	}
}