using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class LandlordPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreferences;

		public LandlordPreferenceInfo() => ListingPreferences = new List<BasePreferenceInfo>();
	}
}