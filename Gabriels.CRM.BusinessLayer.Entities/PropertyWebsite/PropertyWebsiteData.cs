using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite
{
	public class PropertyWebsiteData
	{
		public int IdRequest { get; set; }
		public string DateCreated { get; set; }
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
