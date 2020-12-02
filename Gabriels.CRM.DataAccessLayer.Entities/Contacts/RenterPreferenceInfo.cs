using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class RenterPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreferences;

		public decimal? Budget { get; set; }

		public RenterPreferenceInfo() => ListingPreferences = new List<BasePreferenceInfo>();
	}
}