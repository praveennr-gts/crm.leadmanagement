using Newtonsoft.Json;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class RenterESInfo
	{
		[JsonProperty("listingPreference")] 
		public List<BasePreferenceESInfo> ListingPreference;


		[JsonProperty("budget")]
		public decimal? Budget { get; set; }

		public RenterESInfo() => ListingPreference = new List<BasePreferenceESInfo>();
	}
}