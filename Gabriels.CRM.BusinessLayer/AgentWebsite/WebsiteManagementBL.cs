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

		public WebsiteManagementBL(IWebsiteManagementDAL websiteManagementDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
			_websiteManagementDAL = websiteManagementDAL;
		}

		public async Task<bool> HasWebsiteChangedSincePublish(bool isAgent, string idAgent = null)
            => await _websiteManagementDAL.HasWebsiteChangedSincePublish(_idAppUser, isAgent, idAgent);

		public async Task<bool> IsPaymentCompleted(bool isAgent, string idAgent = null)
			=> await _websiteManagementDAL.IsPaymentCompleted(_idAppUser, isAgent, idAgent);

		public async Task<SyncedToAffinity> MarkWebsiteToBeSyncedToAffinity(bool isAgent, string idAgent = null)
        {
			var result = await _websiteManagementDAL.MarkWebsiteToBeSyncedToAffinity(_idAppUser, isAgent, idAgent);
			return Mapper.Map<SyncedToAffinity>(result);
		}

		public async Task<DateTime?> GetLastPublishDate(bool isAgent, string idAgent = null)
            => await _websiteManagementDAL.GetLastPublishDate(_idAppUser, isAgent, idAgent);

        public async Task<bool> SaveFooterTextAsync(string footerText)
			=> await _websiteManagementDAL.SaveFooterTextAsync(_idAppUser, footerText) > 0;

		public async Task<string> GetFooterTextAsync()
			=> await _websiteManagementDAL.GetFooterTextAsync(_idAppUser);

		public async Task<IEnumerable<Template>> GetHomePageTemplatesAsync(int? idCategory)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplatesAsync(_idAppUser, idCategory);
			return Mapper.Map<List<Template>>(result);
		}

		public async Task<Template> GetHomePageTemplateByIdAsync(int idTemplate)
		{
			var result = await _websiteManagementDAL.GetHomePageTemplateByIdAsync(idTemplate);
			return Mapper.Map<Template>(result);
		}

		public async Task<int> SaveHomePageTemplateAsync(Template template)
			=> await _websiteManagementDAL.SaveHomePageTemplateAsync(_idAppUser, Mapper.Map<TemplateInfo>(template));

		public async Task<bool> SetActiveHomePageTemplateAsync(string idTemplate)
			=> await _websiteManagementDAL.SetActiveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<bool> RemoveHomePageTemplateAsync(string idTemplate)
			=> await _websiteManagementDAL.RemoveHomePageTemplateAsync(_idAppUser, idTemplate) > 0;

		public async Task<StyleGuide> GetStyleGuideAsync()
		{
			var result = await _websiteManagementDAL.GetStyleGuideAsync(_idAppUser);
			return Mapper.Map<StyleGuide>(result);
		}

		public async Task<bool> SetStyleGuideAsync(StyleGuide styleGuide)
			=> await _websiteManagementDAL.SetStyleGuideAsync(_idAppUser, Mapper.Map<StyleGuideInfo>(styleGuide)) > 0;

        public async Task<bool> IsWebsiteLaunchedAsync(string idAgent)
            => await _websiteManagementDAL.IsWebsiteLaunchedAsync(idAgent);
    }
}
