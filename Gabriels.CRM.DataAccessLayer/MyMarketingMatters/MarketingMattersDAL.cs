using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.MyMarketingMatters;

namespace Gabriels.CRM.DataAccessLayer.MyMarketingMatters
{
	class MarketingMattersDAL : BaseDataAccessLayer, IMarketingMattersDAL
	{
		public MarketingMattersDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<string> GetMyMarketingMattersAsync(int iDAccountGroup, int iDAccount)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetMyMarketingMattersConfig", 
				new
				{
					IDAccountGroup = iDAccountGroup,
					IDAccount = iDAccount
				});
		}
	}
}
