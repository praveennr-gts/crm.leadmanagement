using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.MarketingAutomationSettings;

namespace Gabriels.CRM.BusinessLayer.MarketingAutomationSettings
{
	public class MarketingAutomationSettingsBL : BaseBL, IMarketingAutomationSettingsBL
	{
		private readonly IMarketingAutomationSettingsDAL _mkAutomationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public MarketingAutomationSettingsBL(IMarketingAutomationSettingsDAL mkAutomationDAL, IApplicationUserProvider applicationUserProvider)
		{
			_mkAutomationDAL = mkAutomationDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<MarketingAutomationSetting> GetMkAutomationSettingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<MarketingAutomationSetting>(await _mkAutomationDAL.GetMkAutomationSettingsAsync(user.CurrentContext.IdAppUserContext));
		}

		[Authorize(new[] { PermissionKey.ManageMkAutomationSettings })]
		public async Task<int> SaveMkAutomationSettingsAsync(
			IEnumerable<TypeIdValue<string>> printTemplates,
			int idTemplateEmail,
			string templateName,
			bool automaticallySendEblast,
			bool sendToNonCompanyAgents,
			bool sendToAllCompanyAgents,
			bool sendToCompanyAgentsArea,
			bool sendToMatchingBuyers,
			bool sendToPrivateGroup,
			bool sendToSharedGroups,
			bool sendToTags,
			IEnumerable<IntValue> idTags,
			bool createPropertyWebsite,
			int idPropertyWebsiteTemplate,
			bool shareOnSocialMedia)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _mkAutomationDAL.SaveMkAutomationSettingsAsync(
				user.CurrentContext.IdAppUserContext,
				Mapper.Map<IEnumerable<TypeIdValueInfo<string>>>(printTemplates),
				idTemplateEmail,
				templateName,
				automaticallySendEblast,
				sendToNonCompanyAgents,
				sendToAllCompanyAgents,
				sendToCompanyAgentsArea,
				sendToMatchingBuyers,
				sendToPrivateGroup,
				sendToSharedGroups,
				sendToTags,
				Mapper.Map<IEnumerable<IntValueInfo>>(idTags),
				createPropertyWebsite,
				idPropertyWebsiteTemplate,
				shareOnSocialMedia
				);
		}
	}
}