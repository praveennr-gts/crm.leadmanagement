using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SellerPreference
	{
		public List<BasePreference> ListingPreferences;

		public SellerPreference() => ListingPreferences = new List<BasePreference>();
	}
}
