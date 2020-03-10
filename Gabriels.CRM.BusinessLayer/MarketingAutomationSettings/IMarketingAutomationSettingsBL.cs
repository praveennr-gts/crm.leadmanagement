using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.MarketingAutomationSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IMarketingAutomationSettingsBL
	{
		Task<MarketingAutomationSetting> GetMkAutomationSettingsAsync();

		Task<int> SaveMkAutomationSettingsAsync(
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
			bool shareOnSocialMedia);
	}
}