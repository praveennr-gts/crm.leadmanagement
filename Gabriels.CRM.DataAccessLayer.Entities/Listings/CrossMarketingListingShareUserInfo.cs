using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class CrossMarketingListingShareUserInfo : IEntity
	{
		public int IdAppUser { get; set; }
		public String Name { get; set; }
	}
}
