using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Deals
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

		public async Task<IEnumerable<DealStatusInfo>> GetDealStatusesTypesAsync(int idWebsite)
		{
			var result = await QueryAsync<dynamic>("usp_Configuration_GetDealStatusesTypes", new { IdWebsite = idWebsite });

			return Slapper.AutoMapper.MapDynamic<DealStatusInfo>(result);
		}
	}
}