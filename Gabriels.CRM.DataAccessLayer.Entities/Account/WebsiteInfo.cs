using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class WebsiteInfo : IEntity
	{
		public int IdWebsite { get; set; }

		public int ClientIdWebsite { get; set; }

		public string WebsiteUrl { get; set; }

		public string VelocityWebsiteUrl { get; set; }

		public string WebsiteName { get; set; }

		public string CorpWebsiteAccountHierarchy { get; set; }
	}
}