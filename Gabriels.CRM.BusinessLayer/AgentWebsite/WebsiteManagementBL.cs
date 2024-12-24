using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class WebsiteManagementBL : BaseBL, IWebsiteManagementBL
	{
		private readonly IWebsiteManagementDAL _websiteManagementDAL;

		public WebsiteManagementBL(IWebsiteManagementDAL websiteManagementDAL)
		{
			_websiteManagementDAL = websiteManagementDAL;
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.HasWebsiteChangedSincePublish(idAppUser, isAgent);

		public async Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.IsPaymentCompleted(idAppUser, isAgent);

		public async Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true)
		{
			var result = await _websiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(idAppUser, isAgent);
			return Mapper.Map<SyncedToAffinity>(result);
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.GetLastPublishDate(idAppUser, isAgent);

		public async Task<bool> SaveFooterTextAsync(int idAppUser, string footerText)
			=> await _websiteManagementDAL.SaveFooterTextAsync(idAppUser, footerText) > 0;

		public async Task<string> GetFooterTextAsync(int idAppUser)
			=> await _websiteManagementDAL.GetFooterTextAsync(idAppUser);
			
		public async Task<string> GetSSLTicketStatusAsync(int idAppUser)
		{
			var Status = (SSLTicketStatus)await _websiteManagementDAL.GetSSLTicketStatusAsync(idAppUser);
			return Status.GetEnumDescription();
		}

		public async Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplatesAsync(idAppUser, idCategory);
			return Mapper.Map<List<Template>>(result);
		}

		public async Task<Template> GetHomePageTemplateByIdAsync(int idTemplate)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplateByIdAsync(idTemplate);
			return Mapper.Map<Template>(result);
		}

		public async Task<bool> SaveHomePageTemplateAsync(int idAppUser, Template template)
			=> await _websiteManagementDAL.SaveHomePageTemplateAsync(idAppUser, Mapper.Map<TemplateInfo>(template)) > 0;

		public async Task<bool> SetActiveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await _websiteManagementDAL.SetActiveHomePageTemplateAsync(idAppUser, idTemplate) > 0;

		public async Task<bool> RemoveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await _websiteManagementDAL.RemoveHomePageTemplateAsync(idAppUser, idTemplate) > 0;

		public async Task<StyleGuide> GetStyleGuideAsync(int idAppUser)
		{
			var result = await _websiteManagementDAL.GetStyleGuideAsync(idAppUser);
			return Mapper.Map<StyleGuide>(result);
		}

		public async Task<bool> SetStyleGuideAsync(int idAppUser, StyleGuide styleGuide)
			=> await _websiteManagementDAL.SetStyleGuideAsync(idAppUser, Mapper.Map<StyleGuideInfo>(styleGuide)) > 0;
	}
}
