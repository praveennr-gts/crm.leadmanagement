using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class CrossMarketingListingShareOption : IBusinessEntity
	{
		public int IsSharedGlobally { get; set; }
		public List<CrossMarketingListingShareUser> Users { get; set; }
	}
}
