using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;

namespace Gabriels.CRM.DataAccessLayerContracts.MarketingAutomationSettings
{
	[Intercept(InterceptorService.Security)]
	public interface IMarketingAutomationSettingsDAL
	{
		Task<Tuple<IEnumerable<TemplateInfo>, IEnumerable<MarketingAutomationSettingInfo>, IEnumerable<ContactTagInfo>>> GetMkAutomationSettingsAsync(int idAppUserContext);
		Task<int> SaveMkAutomationSettingsAsync(
			int idAppUserContext,
			IEnumerable<TypeIdValueInfo<string>> printTemplates,
			int idTemplateEmail,
			string templateName,
			bool automaticallySendEblast,
			bool sendToNonCompanyAgents,
			bool sendToAllCompanyAgents,
			bool sendToCompanyAgentsArea,
			bool sendToMatchingBuyers,
			bool sendToPrivateGroup,
			IEnumerable<IntValueInfo> idCompanySendOnlyTags,
			IEnumerable<IntValueInfo> idCustomTags,
			bool createPropertyWebsite,
			int idPropertyWebsiteTemplate,
			bool shareOnSocialMedia);
	}
}