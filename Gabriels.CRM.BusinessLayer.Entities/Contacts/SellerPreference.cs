using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class SellerPreference
	{
		public List<ListingPreference> ListingPreferences;

		public int? IdLevelOfInterest { get; set; }


		public SellerPreference() => ListingPreferences = new List<ListingPreference>();
	}
}
