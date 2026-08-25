using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IWebsiteManagementBL
	{
		Task<bool> HasWebsiteChangedSincePublish(bool isAgent, string idAgent = null);

		Task<bool> IsPaymentCompleted(bool isAgent, string idAgent = null);

		Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(bool isAgent, string idAgent = null);

        Task<DateTime?> GetLastPublishDate(bool isAgent, string idAgent = null);

        Task<bool> SaveFooterTextAsync(string footerText);

		Task<string> GetFooterTextAsync();

		Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int? idCategory);

		Task<Template> GetHomePageTemplateByIdAsync(int idTemplate);

		Task<int> SaveHomePageTemplateAsync(Template template);

		Task<bool> SetActiveHomePageTemplateAsync(string idTemplate);

		Task<bool> RemoveHomePageTemplateAsync(string idTemplate);

		Task<StyleGuide> GetStyleGuideAsync();

		Task<bool> SetStyleGuideAsync(StyleGuide styleGuide);

        Task<bool> IsWebsiteLaunchedAsync(string idAgent);
    }
}
