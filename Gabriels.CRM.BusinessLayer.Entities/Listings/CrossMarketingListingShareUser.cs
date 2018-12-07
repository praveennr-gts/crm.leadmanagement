using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class CrossMarketingListingShareUser : IBusinessEntity
	{
		public int IdAppUser { get; set; }
		public String Name { get; set; }
	}
}
