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
			bool sendToSharedGroups,
			bool sendToTags,
			IEnumerable<IntValue> idTags,
			bool createPropertyWebsite,
			int idPropertyWebsiteTemplate,
			bool shareOnSocialMedia);
	}
}