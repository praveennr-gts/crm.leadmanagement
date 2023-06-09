using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Dashboard;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Dashboard;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Dashboard
{
	class DashboardDAL : BaseDataAccessLayer, IDashboardDAL
	{
		public DashboardDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<ActivityTickerInfo> GetActivityTickerCountsAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<ActivityTickerInfo>("usp_CRM_GetDashboardActivityCount", new
			{
				IdAppUserContext = idAppUserContext
			});
		}
	}
}
