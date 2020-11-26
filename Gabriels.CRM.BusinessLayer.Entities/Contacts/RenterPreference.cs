using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class RenterPreference
	{
		public List<BasePreference> ListingPreference;

		public RenterPreference() => ListingPreference = new List<BasePreference>();
	}
}