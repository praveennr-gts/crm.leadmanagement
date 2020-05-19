using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Templates;

namespace Gabriels.CRM.BusinessLayer.Entities.MarketingAutomationSettings
{
	public class MarketingAutomationSetting : IBusinessEntity
	{
		public IEnumerable<Template> TemplatesPrint { get; set; }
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
		public IEnumerable<ContactTag> SendToTagsList { get; set; }
		public bool CreatePropertyWebsite { get; set; }
		public int IdPropertyWebsiteTemplate { get; set; }
		public bool ShareOnSocialMedia { get; set; }
	}
}