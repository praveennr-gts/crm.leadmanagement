using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class RenterPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreference;

		public decimal? Budget { get; set; }

		public RenterPreferenceInfo() => ListingPreference = new List<BasePreferenceInfo>();
	}
}