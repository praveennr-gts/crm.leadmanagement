using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Templates;

namespace Gabriels.CRM.DataAccessLayer.Templates
{
	class TemplatesDAL : BaseDataAccessLayer, ITemplatesDAL
	{
		public TemplatesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType, bool includeTemplateContent)
		{
			return await QueryAsync<TemplateDraftInfo>("usp_CRM_GetTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType, IncludeTemplateContent = includeTemplateContent });
		}

		public async Task<int> SaveTemplateDraftAsync(int idAppUser, int? idTemplate, int templateType, string templateContent, string additionalData)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateDraft", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType, TemplateContent = templateContent, AdditionalData = additionalData });
		}

		public async Task<int> DeleteTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType)
		{
			return await ExecuteAsync("usp_CRM_DeleteTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType });
		}

		public async Task<int> SaveTemplateShareOptionAsync(int idAppUser, int idTemplate, bool isShared, IEnumerable<IntValueInfo> sharedIdAppUsers)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateShareOption", new
			{
				IdAppUser = idAppUser,
				IdTemplate = idTemplate,
				IsShared = isShared ? 1 : 0,
				IdAppUsers = sharedIdAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType)
			});
		}

		public async Task<TemplateShareOptionInfo> GetTemplateShareOptionAsync(int idAppUser, int idTemplate)
		{
			return await GetTemplateShareOptionResultAsync("usp_CRM_GetTemplateShareOption", new { IdAppUser = idAppUser, IdEmailTemplate = idTemplate });
		}

		private async Task<TemplateShareOptionInfo> GetTemplateShareOptionResultAsync(string storedProcedure, object parameters)
		{
			var result = new TemplateShareOptionInfo();
			try
			{
				var resultSets = await QueryMultipleAsync<int, dynamic>(storedProcedure, parameters);

				var shareType = resultSets.Item1.FirstOrDefault();
				if (Enum.IsDefined(typeof(ShareType), shareType))
				{
					result.Type = (ShareType) shareType;
				}
				else
				{
					throw new CRMException("Invalid template ShareType value.");
				}

				result.Users = Slapper.AutoMapper.MapDynamic<TemplateShareUserInfo>(resultSets.Item2).ToList();
			}
			catch (Exception ex)
			{
				throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters), ex);
			}

			ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters)));

			return result;
		}		
	}
}