using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.DataAccessLayer.QuickSearch
{
	class QuickSearchConfigurationDAL : BaseDataAccessLayer, IQuickSearchConfigurationDAL
	{
		public QuickSearchConfigurationDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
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
