using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LandlordPreference
	{
		public List<BasePreference> ListingPreferences;

		public LandlordPreference() => ListingPreferences = new List<BasePreference>();
	}
}