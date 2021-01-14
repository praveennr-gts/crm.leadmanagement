using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class RenterPreference
	{
		public List<ListingPreference> ListingPreferences;

		public decimal? Budget { get; set; }

		public int? IdLevelOfInterest { get; set; }


		public RenterPreference() => ListingPreferences = new List<ListingPreference>();
	}
}