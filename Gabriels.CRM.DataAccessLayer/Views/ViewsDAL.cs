using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Views;
using Gabriels.CRM.DataAccessLayer.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Views;

namespace Gabriels.CRM.DataAccessLayer.Views
{
	class ViewsDAL : BaseDataAccessLayer, IViewsDAL
	{
		public ViewsDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<ViewFeatureFlagsInfo>> GetViewsFeatureFlagsAsync()
		{
			var viewsFeatureFlags = await QueryAsync<dynamic>("usp_CRM_GetViewsFeatureFlags");

			return Slapper.AutoMapper.MapDynamic<ViewFeatureFlagsInfo>(viewsFeatureFlags);
		}
	}
}
