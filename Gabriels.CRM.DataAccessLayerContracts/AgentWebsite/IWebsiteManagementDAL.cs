using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IWebsiteManagementDAL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent, string idAgent = null);

        Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent, string idAgent = null);

		Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent, string idAgent = null);

        Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent, string idAgent = null);

        Task<int> SaveFooterTextAsync(int idAppUser, string footerText);

		Task<string> GetFooterTextAsync(int idAppUser);

		Task<IEnumerable<TemplateInfo>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory);

		Task<TemplateInfo> GetHomePageTemplateByIdAsync(int idTemplate);

		Task<int> SaveHomePageTemplateAsync(int idAppUser, TemplateInfo template);

		Task<int> SetActiveHomePageTemplateAsync(int idAppUser, string idTemplate);

		Task<int> RemoveHomePageTemplateAsync(int idAppUser, string idTemplate);

		Task<StyleGuideInfo> GetStyleGuideAsync(int idAppUser);

		Task<int> SetStyleGuideAsync(int idAppUser, StyleGuideInfo styleGuide);

        Task<bool> IsWebsiteLaunchedAsync(string idAgent);
    }
}
