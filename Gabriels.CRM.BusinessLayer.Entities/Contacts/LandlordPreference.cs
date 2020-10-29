using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LandlordPreference
	{
		public List<BasePreference> ListingPreference;

		public LandlordPreference() => ListingPreference = new List<BasePreference>();
	}
}