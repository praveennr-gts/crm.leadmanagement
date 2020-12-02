using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class SellerPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreferences;
		
		public SellerPreferenceInfo() => ListingPreferences = new List<BasePreferenceInfo>();
	}
}