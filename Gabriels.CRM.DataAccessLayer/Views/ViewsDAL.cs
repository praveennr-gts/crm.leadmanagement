using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Views;
using Gabriels.CRM.DataAccessLayerContracts.Views;

namespace Gabriels.CRM.DataAccessLayer.Views
{
	class ViewsDAL : BaseDataAccessLayer, IViewsDAL
	{
		public async Task<IEnumerable<ViewFeatureFlagsInfo>> GetViewsFeatureFlagsAsync()
		{
			return await QueryAsync(async connection =>
			{
				var contexts = await connection.QueryAsync("usp_CRM_GetViewsFeatureFlags", null, null, Configuration.SqlTimeout, CommandType.StoredProcedure);

				return Slapper.AutoMapper.MapDynamic<ViewFeatureFlagsInfo>(contexts);
			});
		}
	}
}
