using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;

namespace Gabriels.CRM.DataAccessLayer.Entities.MarketingAutomationSettings
{
	public class MarketingAutomationSettingInfo : IEntity
	{
		public IEnumerable<TemplateInfo> TemplatesPrint { get; set; }
		public int IdTemplateEmail { get; set; }
		public string TemplateName { get; set; }
		public string PreviewImageUrl { get; set; }
		public bool AutomaticallySendEblast { get; set; }
		public bool SendToNonCompanyAgents { get; set; }
		public bool SendToAllCompanyAgents { get; set; }
		public bool SendToCompanyAgentsArea { get; set; }
		public bool SendToMatchingBuyers { get; set; }
		public bool SendToPrivateGroup { get; set; }
		public bool SendToSharedGroups { get; set; }
		public bool SendToTags { get; set; }
		public IEnumerable<ContactTagInfo> SendToTagsList { get; set; }
		public bool CreatePropertyWebsite { get; set; }
		public int IdPropertyWebsiteTemplate { get; set; }
		public bool ShareOnSocialMedia { get; set; }
	}
}
