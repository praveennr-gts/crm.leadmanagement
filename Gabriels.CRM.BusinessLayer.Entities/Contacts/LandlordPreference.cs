using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LandlordPreference
	{
		public List<ListingPreference> ListingPreferences;

		public LandlordPreference() => ListingPreferences = new List<ListingPreference>();
	}
}