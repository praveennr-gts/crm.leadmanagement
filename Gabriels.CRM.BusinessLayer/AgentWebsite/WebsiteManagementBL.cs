using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class WebsiteManagementBL : BaseBL, IWebsiteManagementBL
	{
		private readonly int _idAppUser; 
		private readonly IWebsiteManagementDAL _websiteManagementDAL;

		public WebsiteManagementBL(IWebsiteManagementDAL websiteManagementDAL, IApplicationUserProvider applicationUserProvider)
		{
			_idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
			_websiteManagementDAL = websiteManagementDAL;
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.HasWebsiteChangedSincePublish(_idAppUser, isAgent);

		public async Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.IsPaymentCompleted(_idAppUser, isAgent);

		public async Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true)
		{
			var result = await _websiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(_idAppUser, isAgent);
			return Mapper.Map<SyncedToAffinity>(result);
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true)
			=> await _websiteManagementDAL.GetLastPublishDate(_idAppUser, isAgent);

		public async Task<bool> SaveFooterTextAsync(int idAppUser, string footerText)
			=> await _websiteManagementDAL.SaveFooterTextAsync(_idAppUser, footerText) > 0;

		public async Task<string> GetFooterTextAsync(int idAppUser)
			=> await _websiteManagementDAL.GetFooterTextAsync(_idAppUser);
			
		public async Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplatesAsync(_idAppUser, idCategory);
			return Mapper.Map<List<Template>>(result);
		}

		public async Task<Template> GetHomePageTemplateByIdAsync(int idTemplate)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplateByIdAsync(idTemplate);
			return Mapper.Map<Template>(result);
		}

		public async Task<int> SaveHomePageTemplateAsync(int idAppUser, Template template)
			=> await _websiteManagementDAL.SaveHomePageTemplateAsync(_idAppUser, Mapper.Map<TemplateInfo>(template));

		public async Task<bool> SetActiveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await _websiteManagementDAL.SetActiveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<bool> RemoveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await _websiteManagementDAL.RemoveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<StyleGuide> GetStyleGuideAsync(int idAppUser)
		{
			var result = await _websiteManagementDAL.GetStyleGuideAsync(_idAppUser);
			return Mapper.Map<StyleGuide>(result);
		}

		public async Task<bool> SetStyleGuideAsync(int idAppUser, StyleGuide styleGuide)
			=> await _websiteManagementDAL.SetStyleGuideAsync(_idAppUser, Mapper.Map<StyleGuideInfo>(styleGuide)) > 0;
	}
}
