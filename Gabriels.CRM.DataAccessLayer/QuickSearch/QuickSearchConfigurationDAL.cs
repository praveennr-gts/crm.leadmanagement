using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.DataAccessLayer.QuickSearch
{
	class QuickSearchConfigurationDAL : BaseDataAccessLayer, IQuickSearchConfigurationDAL
	{
		public QuickSearchConfigurationDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<QuickSearchConfigurationInfo> GetQuickSearchConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<QuickSearchConfigurationInfo>("usp_CRM_GetQuickSearchConfiguration",
				new
				{
					IdWebsite = idWebsite
				});
		}
	}
}
