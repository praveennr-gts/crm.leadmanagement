using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class BaseContactPreferenceInfo
	{
		public List<ListingPreferenceInfo> ListingPreferences;		

		public int? IdLevelOfInterest { get; set; }

		public decimal? Budget { get; set; }


		public BaseContactPreferenceInfo() => ListingPreferences = new List<ListingPreferenceInfo>();
	}

	public class LandlordPreferenceInfo : BaseContactPreferenceInfo { }

	public class RenterPreferenceInfo : BaseContactPreferenceInfo { }

	public class SellerPreferenceInfo : BaseContactPreferenceInfo { }
}