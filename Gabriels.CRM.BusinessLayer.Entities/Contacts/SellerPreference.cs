using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SellerPreference
	{
		public List<BasePreference> ListingPreference;

		public SellerPreference() => ListingPreference = new List<BasePreference>();
	}
}
