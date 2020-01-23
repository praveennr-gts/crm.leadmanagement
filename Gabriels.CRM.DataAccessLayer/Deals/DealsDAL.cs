using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
		
		public async Task<IEnumerable<DealSideInfo>> GetDealSidesStatusesAsync(int idWebsite)
		{
			var result = await QueryAsync<dynamic>("usp_Configuration_GetDealSides", new { IdWebsite = idWebsite });

			return Slapper.AutoMapper.MapDynamic<DealSideInfo>(result);
		}

		public async Task<DealInfo> GetDealByIdDealAsync(int idDeal, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<DealInfo>("usp_CRM_GetDealById", new { IdDeal = idDeal, AuthenticationToken = authenticationToken });

		}

		public async Task<Tuple<IEnumerable<DealInfo>, int>> GetDealsAsync(int idAppUser, int? recordsFrom, int? recordsTo, string searchTerm, string orderBy,
			bool? orderAscending, int? idDealStatus, int? idDealType, DateTime? startDate, DateTime? endDate,
			IEnumerable<ContactTypeInfo> contactTypes)
		{
			var result = await QueryAsync<DealInfo>("usp_CRM_GetDeals", new
			{

				EndDate = endDate,
				StartDate = startDate,
				IdDealType = idDealType,
				IdDealStatus = idDealStatus,
				OrderAscending = orderAscending,
				IdAppUser = idAppUser,
				OrderBy = orderBy,
				SearchTerm = searchTerm,
				ContactType = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo
			});

			
			return new Tuple<IEnumerable<DealInfo>, int>(result, result.Any() ? result.First().TotalResults : 0);
		}
	}
}