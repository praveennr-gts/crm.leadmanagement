using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class RenterPreference
	{
		public List<BasePreference> ListingPreferences;

		public decimal? Budget { get; set; }

		public RenterPreference() => ListingPreferences = new List<BasePreference>();
	}
}