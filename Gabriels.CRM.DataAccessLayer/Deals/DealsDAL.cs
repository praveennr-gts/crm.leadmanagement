using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Deals
{
	class DealsDAL : BaseDataAccessLayer, IDealsDAL
	{
		private IContactsByContactIdsAllFieldsResultGetter _contactsByContactIdsAllFieldsResultGetter;
		public DealsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public DealsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IContactsByContactIdsAllFieldsResultGetter contactsByContactIdsAllFieldsResultGetter)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
			_contactsByContactIdsAllFieldsResultGetter = contactsByContactIdsAllFieldsResultGetter;
		}

		public async Task<IEnumerable<DealTypeInfo>> GetDealTypesStatusesAsync(int idWebsite)
		{
			var result = await QueryAsync<dynamic>("usp_Configuration_GetDealTypesStatuses", new { IdWebsite = idWebsite });

			return Slapper.AutoMapper.MapDynamic<DealTypeInfo>(result);
		}

		public async Task<DealInfo> GetDealByIdDealAsync(int idDeal, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<DealInfo>("usp_CRM_GetDealById", new { IdDeal = idDeal, AuthenticationToken = authenticationToken });
		
		}
	}
}