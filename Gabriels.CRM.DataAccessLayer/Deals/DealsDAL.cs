using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Templates
{
	class DealsDAL : BaseDataAccessLayer, IDealsDAL
	{
		public DealsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<DealTypeInfo>> GetDealTypesAsync(int idWebsite)
		{
			return await QueryAsync<DealTypeInfo>("usp_Configuration_GetDealTypes", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<DealStatusInfo>> GetDealStatusesAsync(int idWebsite)
		{
			return await QueryAsync<DealStatusInfo>("usp_Configuration_GetDealStatuses", new { IdWebsite = idWebsite });
		}
	}
}