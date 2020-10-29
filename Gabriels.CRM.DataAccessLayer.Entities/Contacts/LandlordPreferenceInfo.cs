using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class LandlordPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreference;

		public LandlordPreferenceInfo() => ListingPreference = new List<BasePreferenceInfo>();
	}
}