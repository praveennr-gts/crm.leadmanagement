using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;

namespace Gabriels.CRM.DataAccessLayer.Authorization
{
	class AuthorizationDAL : BaseDataAccessLayer, IAuthorizationDAL
	{
		public async Task<IEnumerable<ContextInfo>> GetApplicationUserContextsAsync(int idAppUser)
		{
			return await QueryAsync(async connection =>
			{
				var contexts = await connection.QueryAsync("usp_CRM_GetAppUserContexts", new { idAppUser }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

				return Slapper.AutoMapper.MapDynamic<ContextInfo>(contexts);
			});
		}

		public async Task<IReadOnlyList<ViewInfo>> GetViewsAsync()
		{
			return await QueryAsync(async connection =>
			{
				var contexts = await connection.QueryAsync("usp_CRM_GetViews", null, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

				return Slapper.AutoMapper.MapDynamic<ViewInfo>(contexts).ToList();
			});
		}
	}
}
