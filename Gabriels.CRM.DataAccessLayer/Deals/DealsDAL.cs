using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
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

		public DealsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public DealsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IContactsByContactIdsAllFieldsResultGetter contactsByContactIdsAllFieldsResultGetter)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
			_contactsByContactIdsAllFieldsResultGetter = contactsByContactIdsAllFieldsResultGetter;
		}

		public async Task<IEnumerable<DealTypeInfo>> GetDealTypesStatusesAsync(int idWebsite, bool isAdminUser)
		{
			var result = await QueryAsync<dynamic>("usp_Configuration_GetDealTypesStatuses",
				new {
					IdWebsite = idWebsite,
					IsAdminUser = isAdminUser
				});
			return Slapper.AutoMapper.MapDynamic<DealTypeInfo>(result);
		}

		public async Task<IEnumerable<DealSideInfo>> GetDealSidesAsync(int idWebsite)
		{
			var result = await QueryAsync<dynamic>("usp_Configuration_GetDealSides", new {IdWebsite = idWebsite});
			return Slapper.AutoMapper.MapDynamic<DealSideInfo>(result);
		}

		public async Task<DealInfo> GetDealByIdDealAsync(int idDeal, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<DealInfo>("usp_CRM_GetDealById",
				new {IdDeal = idDeal, IdAppUserContext = idAppUserContext});
		}

		public async Task<Tuple<IEnumerable<DealInfo>, int>> GetDealsAsync(int idAppUserContext, int? recordsFrom,
			int? recordsTo, string searchTerm, string orderBy, bool? orderAscending, int? idDealStatus, int? idDealType,
			DateTime? startDate, DateTime? endDate, IEnumerable<ContactTypeInfo> contactTypes)
		{
			var result = (await QueryAsync<DealInfo>("usp_CRM_GetDeals", new
			{
				EndDate = endDate,
				StartDate = startDate,
				IdDealType = idDealType,
				IdDealStatus = idDealStatus,
				OrderAscending = orderAscending,
				IdAppUserContext = idAppUserContext,
				OrderBy = orderBy,
				SearchTerm = searchTerm,
				ContactType = contactTypes.AsTableValuedParameter(TVPType.ContactType, TVPColumnDefinition.ContactType),
				RecordsFrom = recordsFrom,
				RecordsTo = recordsTo
			})).ToList();
			
			var totalResults = result.Any() ? result.First().TotalResults : 0;

			return new Tuple<IEnumerable<DealInfo>, int>(result, totalResults);
		}

		public async Task<IEnumerable<DealInfo>> GetDealsByIdLeadAsync(int idLead)
		{
			return await QueryAsync<DealInfo>("usp_CRM_GetDealsByIdLead", new {IdLead = idLead});
		}

		public async Task<int> AddDealAsync(int idAccount, int idAccountGroup, string idUser, int idAppUser, int idLead,
			int? idReferralAgent, string idListing, int? idDealStatus, string displayAddress, double listingPrice, string mlsId,
			double contractPrice, DateTime? startDate, DateTime? closingDate, int idDealSide,
			IEnumerable<StringValueInfo> idsAgentBuy, IEnumerable<StringValueInfo> idsAgentList, int? idDealType,
			double? referralAmount, decimal? referralRate, double? commissionBuy, double? commissionList,
			DateTime? paidDate)
		{
			return await ExecuteAsync("usp_CRM_CreateDeal", new
			{
				IdAppUser = idAppUser,
				IdLead = idLead,
				IdReferralAgent = idReferralAgent,
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				AddressDisplay = displayAddress,
				IdListing = idListing,
				IdDealStatus = idDealStatus,
				ListingPrice = listingPrice,
				MLSId = mlsId,
				ContractPrice = contractPrice,
				StartDate = startDate,
				ClosingDate = closingDate,
				IdDealSide = idDealSide,
				IdsAgentBuy = (idsAgentBuy ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				IdsAgentList = (idsAgentList ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				CreatedBy = idUser,
				IdDealType = idDealType,
				ReferralAmount = referralAmount,
				ReferralRate = referralRate,
				CommissionBuy = commissionBuy,
				CommissionList = commissionList,
				PaidDate = paidDate
			});
		}

		public async Task<int> UpdateDealAsync(int idDeal, int? idLead, int? idReferralAgent, int? idDealStatus, double? listingPrice,
			double? contractPrice, DateTime? startDate, DateTime? closingDate, int? idDealSide,
			IEnumerable<StringValueInfo> idsAgentBuy, IEnumerable<StringValueInfo> idsAgentList, double? commissionBuy,
			double? commissionList, int? idDealType, DateTime? paidDate, double? referralAmount, decimal? referralRate)
		{
			return await ExecuteAsync("usp_CRM_UpdateDeal", new
			{
				IdDeal = idDeal,
				IdDealStatus = idDealStatus,
				IdDealType = idDealType,
				IdLead = idLead,
				IdReferralAgent = idReferralAgent,
				ListingPrice = listingPrice,
				ContractPrice = contractPrice,
				StartDate = startDate,
				ClosingDate = closingDate,
				IdDealSide = idDealSide,
				IdsAgentBuy = (idsAgentBuy ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				IdsAgentList = (idsAgentList ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				CommissionBuy = commissionBuy,
				CommissionList = commissionList,
				PaidDate = paidDate,
				ReferralAmount = referralAmount,
				ReferralRate = referralRate
			});
		}

		public async Task<int> DeleteDeal(int idDeal)
		{
			return await ExecuteAsync("usp_CRM_DeleteDeal", new {IdDeal = idDeal});
		}
	}
}
