using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class SellerPreferenceInfo
	{
		public List<BasePreferenceInfo> ListingPreference;
		
		public SellerPreferenceInfo() => ListingPreference = new List<BasePreferenceInfo>();
	}
}