using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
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
			var mkAutomationSettingsInfoItems = await _mkAutomationDAL.GetMkAutomationSettingsAsync(user.CurrentContext.IdAppUserContext);

			var result = Mapper.Map<MarketingAutomationSetting>(mkAutomationSettingsInfoItems.Item2.FirstOrDefault());
			result.TemplatesPrint = Mapper.Map<IEnumerable<Template>>(mkAutomationSettingsInfoItems.Item1);
			result.SendToTagsList = Mapper.Map<IEnumerable<ContactTag>>(mkAutomationSettingsInfoItems.Item3);

			return result;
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
			IEnumerable<IntValue> idCompanySendOnlyTags,
			IEnumerable<IntValue> idCustomTags,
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
				Mapper.Map<IEnumerable<IntValueInfo>>(idCompanySendOnlyTags),
				Mapper.Map<IEnumerable<IntValueInfo>>(idCustomTags),
				createPropertyWebsite,
				idPropertyWebsiteTemplate,
				shareOnSocialMedia
				);
		}
	}
}