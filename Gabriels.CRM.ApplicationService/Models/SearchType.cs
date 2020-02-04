using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.ApplicationService.Models
{
	public enum SearchType
	{
		Listings = 1,
		ExpiredListings = 2,
		PocketListings = 3,
		OfflineListings = 4,
		Agents = 5
	}
}