using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Website : IBusinessEntity
	{
		public int IdWebsite { get; set; }

		public int ClientIdWebsite { get; set; }

		public string WebsiteUrl { get; set; }
		
		public string VelocityWebsiteUrl { get; set; }
		
		public string WebsiteName { get; set; }
		
		public string WebsiteDisplayName { get; set; }

		public string CorpWebsiteAccountHierarchy { get; set; }

		public Website() { }

		public Website(int idWebsite, string websiteUrl, string websiteName)
		{
			IdWebsite = idWebsite;
			WebsiteUrl = websiteUrl;
			WebsiteName = websiteName;
		}
	}
}