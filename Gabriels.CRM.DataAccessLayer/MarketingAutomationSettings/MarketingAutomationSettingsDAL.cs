using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.MarketingAutomationSettings;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.MarketingAutomationSettings;

namespace Gabriels.CRM.DataAccessLayer.MarketingAutomationSettings
{
	class MarketingAutomationSettingsDAL : BaseDataAccessLayer, IMarketingAutomationSettingsDAL
	{
		public MarketingAutomationSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<Tuple<IEnumerable<TemplateInfo>, IEnumerable<MarketingAutomationSettingInfo>, IEnumerable<ContactTagInfo>>> GetMkAutomationSettingsAsync(int idAppUserContext)
		{
			return await QueryMultipleAsync<TemplateInfo, MarketingAutomationSettingInfo, ContactTagInfo>("usp_CRM_GetMkAutomationSettings", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<int> SaveMkAutomationSettingsAsync(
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
			bool shareOnSocialMedia)
		{
			return await ExecuteAsync("usp_CRM_SaveMkAutomationSettings", new
			{
				IdAppUserContext = idAppUserContext,
				PrintTemplates = (printTemplates ?? new List<TypeIdValueInfo<string>>()).AsTableValuedParameter(TVPType.IdValue, TVPColumnDefinition.IdValueType),
				IdTemplateEmail = idTemplateEmail,
				TemplateName = templateName,
				AutomaticallySendEblast = automaticallySendEblast ? 1 : 0,
				SendToNonCompanyAgents = sendToNonCompanyAgents ? 1 : 0,
				SendToAllCompanyAgents = sendToAllCompanyAgents ? 1 : 0,
				SendToCompanyAgentsArea = sendToCompanyAgentsArea ? 1 : 0,
				SendToMatchingBuyers = sendToMatchingBuyers ? 1 : 0,
				SendToPrivateGroup = sendToPrivateGroup ? 1 : 0,
				IdCompanySendOnlyTags = (idCompanySendOnlyTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				IdCustomTags = (idCustomTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				CreatePropertyWebsite = createPropertyWebsite ? 1 : 0,
				IdPropertyWebsiteTemplate = idPropertyWebsiteTemplate,
				ShareOnSocialMedia = shareOnSocialMedia ? 1 : 0
			});
		}
	}
}