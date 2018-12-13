using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class CrossMarketingListingShareOptionInfo : IEntity
	{
		public int IsSharedGlobally { get; set; }
		public List<CrossMarketingListingShareUserInfo> Users { get; set; }
	}
}