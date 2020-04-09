using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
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
			var resultSets = await QueryMultipleAsync<dynamic,dynamic>("usp_CRM_GetAppUserContexts", new { idAppUser });

			if (resultSets == null)
				return new List<ContextInfo>();

			var contexts = Slapper.AutoMapper.MapDynamic<ContextInfo>(resultSets.Item1).ToList();

			var contextsAccounts = Slapper.AutoMapper.MapDynamic<ContextAccountInfo>(resultSets.Item2).ToList();

			foreach (var context in contexts)
			{
				context.ContextAccounts = contextsAccounts.Where(c => c.IdAppUserContext == context.IdAppUserContext);
			}
			
			return contexts;
		}

		public async Task<IEnumerable<ViewInfo>> GetViewsAsync()
		{
			var contexts = await QueryAsync<dynamic>("usp_CRM_GetViews");

			return Slapper.AutoMapper.MapDynamic<ViewInfo>(contexts);
		}
	}
}
