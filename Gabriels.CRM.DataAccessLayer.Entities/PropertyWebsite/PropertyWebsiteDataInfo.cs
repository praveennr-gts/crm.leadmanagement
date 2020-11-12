using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite
{
	public class PropertyWebsiteDataInfo: IEntity
	{
		public int IdRequest { get; set; }
		public DateTime DateCreated { get; set; }
		public DateTime? DateExpired { get; set; }
		public DateTime? DateRenewed { get; set; }
		public int IdPropertyWebsite { get; set; }
		public int ProcessStatus { get; set; }
		public int? IdTemplate { get; set; }
		public string WebsiteUrl { get; set; }
		public string OpenHousePortalUrl { get; set; }
		public string DedicatedDomain { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public string SiteSettings { get; set; }
		public string ResponseLog { get; set; }
	}
}
