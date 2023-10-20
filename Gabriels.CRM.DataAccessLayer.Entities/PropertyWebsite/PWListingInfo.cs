using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite
{
	public class PWListingInfo: IEntity
	{
		public string IdListing { get; set; }
		public DateTime DateCreated { get; set; }
    }
}
