using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Authorization
{
	class AuthorizationDAL : BaseDataAccessLayer, IAuthorizationDAL
	{
		public AuthorizationDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<ContextInfo>> GetApplicationUserContextsAsync(int idAppUser)
		{
			var contexts = await QueryAsync<dynamic>("usp_CRM_GetAppUserContexts", new { idAppUser });

			return Slapper.AutoMapper.MapDynamic<ContextInfo>(contexts);
		}

		public async Task<IEnumerable<ViewInfo>> GetViewsAsync()
		{
			var contexts = await QueryAsync<dynamic>("usp_CRM_GetViews");

			return Slapper.AutoMapper.MapDynamic<ViewInfo>(contexts);
		}
	}
}
