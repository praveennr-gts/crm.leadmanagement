using System;
namespace Gabriels.CRM.BusinessLayer.Entities.ComingSoonPropertyWebsite
{
	public class ComingSoonPropertyWebsiteData
	{
		public int IdRequest { get; set; }
		public string DateCreated { get; set; }
		public DateTime DateTimeToCountdown { get; set; }
		public int Timezone { get; set; }
		public int ProcessStatus { get; set; } // 0,1,2,-1, -10 (inactivated)
		public int IdPropertyWebsite { get; set; }
		public int IdComingSoonPropertyWebsite { get; set; }
		public int IdPocketListing { get; set; }
		public string WebsiteUrl { get; set; }
		public string DedicatedDomain { get; set; }
		public string BackgroundImageUrl { get; set; }
		public string PropertyNameHeadline { get; set; }
		public string PropertySubHeadline { get; set; }
		public string PropertyDescriptionMinimal { get; set; }
		public string AgentEmail { get; set; }
		public string AutoresponderMessage { get; set; }
		
	}
}
