using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SellerPreference
	{
		public List<ListingPreference> ListingPreferences;

		public SellerPreference() => ListingPreferences = new List<ListingPreference>();
	}
}
