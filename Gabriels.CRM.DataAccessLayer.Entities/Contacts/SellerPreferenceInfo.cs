using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class SellerPreferenceInfo
	{
		public List<ListingPreferenceInfo> ListingPreferences;
		
		public SellerPreferenceInfo() => ListingPreferences = new List<ListingPreferenceInfo>();
	}
}