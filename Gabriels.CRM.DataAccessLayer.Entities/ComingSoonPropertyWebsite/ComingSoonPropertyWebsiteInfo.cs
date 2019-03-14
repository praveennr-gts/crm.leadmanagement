using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ComingSoonPropertyWebsite
{
	public class ComingSoonPropertyWebsiteDataInfo : IEntity
	{
		public int IdRequest { get; set; }
		public DateTime? DateCreated { get; set; }
		public DateTime DateTimeToCountdown { get; set; }
		public int Timezone { get; set; }
		public int ProcessStatus { get; set; }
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