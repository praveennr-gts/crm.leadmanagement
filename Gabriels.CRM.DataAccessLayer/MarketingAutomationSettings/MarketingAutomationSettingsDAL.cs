using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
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

		public async Task<MarketingAutomationSettingInfo> GetMkAutomationSettingsAsync(int idAppUserContext)
		{
			return await GetMkAutomationSettingsResultAsync("usp_CRM_GetMkAutomationSettings", new { IdAppUserContext = idAppUserContext });
		}

		private async Task<MarketingAutomationSettingInfo> GetMkAutomationSettingsResultAsync(string storedProcedure, object parameters)
		{
			var result = new MarketingAutomationSettingInfo();
			try
			{
				var resultSets = await QueryMultipleAsync<dynamic, dynamic, dynamic>(storedProcedure, parameters);

				result = Slapper.AutoMapper.MapDynamic<MarketingAutomationSettingInfo>(resultSets.Item2).FirstOrDefault();

				result.TemplatesPrint = Slapper.AutoMapper.MapDynamic<TemplateInfo>(resultSets.Item1);

				result.SendToTagsList = Slapper.AutoMapper.MapDynamic<ContactTagInfo>(resultSets.Item3);
			}
			catch (Exception ex)
			{
				throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters), ex);
			}

			ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters)));

			return result;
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
			bool sendToSharedGroups,
			bool sendToTags,
			IEnumerable<IntValueInfo> idTags,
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
				SendToSharedGroups = sendToSharedGroups ? 1 : 0,
				SendToTags = sendToTags ? 1 : 0,
				IdTags = (idTags ?? new List<IntValueInfo>()).AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				CreatePropertyWebsite = createPropertyWebsite ? 1 : 0,
				IdPropertyWebsiteTemplate = idPropertyWebsiteTemplate,
				ShareOnSocialMedia = shareOnSocialMedia ? 1 : 0
			});
		}
	}
}