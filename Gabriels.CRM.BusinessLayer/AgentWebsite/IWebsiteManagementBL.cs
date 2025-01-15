using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IWebsiteManagementBL
	{
		Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true);

		Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true);

		Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true);

		Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true);

		Task<bool> SaveFooterTextAsync(int idAppUser, string footerText);

		Task<string> GetFooterTextAsync(int idAppUser);
		
		Task<string> GetSSLTicketStatusAsync(int idAppUser);

		Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory);

		Task<Template> GetHomePageTemplateByIdAsync(int idTemplate);

		Task<bool> SaveHomePageTemplateAsync(int idAppUser, Template template);

		Task<bool> SetActiveHomePageTemplateAsync(int idAppUser, string idTemplate);

		Task<bool> RemoveHomePageTemplateAsync(int idAppUser, string idTemplate);

		Task<StyleGuide> GetStyleGuideAsync(int idAppUser);

		Task<bool> SetStyleGuideAsync(int idAppUser, StyleGuide styleGuide);
	}
}
