using Dapper;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using pw = Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;

namespace Gabriels.CRM.DataAccessLayer.EnterListings
{
	public class EnterListingsDAL : BaseDataAccessLayer, IEnterListingsDAL
	{
		public EnterListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<ListingTypeInfo>> GetListingTypesAsync()
			=> await QueryAsync<ListingTypeInfo>("usp_Configuration_GetEL_ListingType");

		public async Task<IEnumerable<ListingStatusInfo>> GetListingStatusAsync()
			=> await QueryAsync<ListingStatusInfo>("usp_Configuration_GetEL_ListingStatus");

		public async Task<IEnumerable<ListingPropertyTypeInfo>> GetPropertyTypesAsync()
			=> await QueryAsync<ListingPropertyTypeInfo>("usp_Configuration_GetEL_PropertyType");

		public async Task<IEnumerable<FinancialTimePeriodInfo>> GetFinancialTimePeriodsAsync()
			=> await QueryAsync<FinancialTimePeriodInfo>("usp_Configuration_GetEL_FinancialTimePeriod");

		public async Task<IEnumerable<OpenhouseTimeInfo>> GetOpenhouseTimesAsync()
			=> await QueryAsync<OpenhouseTimeInfo>("usp_Configuration_GetEL_OpenhouseTime");

		public async Task<IEnumerable<OpenhouseTypeInfo>> GetOpenhouseTypesAsync()
			=> await QueryAsync<OpenhouseTypeInfo>("usp_Configuration_GetEL_OpenhouseType");

		public async Task<IEnumerable<PhoneTypeInfo>> GetPhoneTypesAsync()
			=> await QueryAsync<PhoneTypeInfo>("usp_Configuration_GetEL_PhoneType");

		public async Task<IEnumerable<LanguageInfo>> GetLanguagesAsync()
			=> await QueryAsync<LanguageInfo>("usp_Configuration_GetEL_Languages");

		public async Task<pw.ListingInfo> SaveEnterListingAsync(EnterListingInfo enterListingInfo, int idAppuserContext)
			=> await QueryFirstOrDefaultAsync<pw.ListingInfo>("usp_CRM_SaveEnterListings", new
			{
				IdAppuserContext = idAppuserContext,
				enterListingInfo.IdAccount,
				enterListingInfo.IdAccountGroup,
				enterListingInfo.IdListingType,
				enterListingInfo.IdListingStatus,
				enterListingInfo.IdPropertyType,
				enterListingInfo.IdListing,
				enterListingInfo.IdMLS,
				enterListingInfo.BuiltYear,
				enterListingInfo.BuildingName,
				enterListingInfo.Address,
				enterListingInfo.UnitAptId,
				enterListingInfo.AddrDisplay,
				enterListingInfo.AddrCountry,
				enterListingInfo.AddrCity,
				enterListingInfo.AddrState,
				enterListingInfo.AddrZip,
				enterListingInfo.AddrNeighborhood,
				enterListingInfo.Subdivision,
				enterListingInfo.Price,
				enterListingInfo.RealEstateTaxAnnual,
				enterListingInfo.RealEstateTaxMonthly,
				enterListingInfo.ListedPrice,
				enterListingInfo.SoldPrice,
				enterListingInfo.SoldDate,
				enterListingInfo.Bedroom,
				enterListingInfo.BathsFull,
				enterListingInfo.BathsPartial,
				enterListingInfo.SqFeetInterior,
				enterListingInfo.LotAcreage,
				enterListingInfo.RoomsTotal,
				enterListingInfo.AreaDescription,
				enterListingInfo.SchoolDistrictId,
				enterListingInfo.SchoolElementary,
				enterListingInfo.SchoolHigh,
				enterListingInfo.SchoolMiddle,
				enterListingInfo.IdFinancialTimePeriod,
				enterListingInfo.ProcessStatus,
				enterListingInfo.DateCreated,
				EnterListingsAgents = (enterListingInfo.EnterListingsAgents ??
				                       new List<EnterListingsAgentInfo>()).AsTableValuedParameter(
					TVPType.EnterListingsAgents, TVPColumnDefinition.EnterListingsAgents),
				EnterListingsOpenHouses = (enterListingInfo.EnterListingsOpenHouses ??
				                           new List<EnterListingsOpenHouseInfo>()).AsTableValuedParameter(
					TVPType.EnterListingsOpenHouses, TVPColumnDefinition.EnterListingsOpenHouses),
				enterListingInfo.IdLanguage,
				Amenities = (enterListingInfo.Amenities ??
                                           new List<AmenitiesInfo>()).AsTableValuedParameter(
                    TVPType.Amenities, TVPColumnDefinition.Amenities),
                EnterListingsMultimedia = (enterListingInfo.EnterListingsMultimedia ??
				                           new List<TypeMultimediaInfo>()).AsTableValuedParameter(
					TVPType.EnterListingsMultimedia, TVPColumnDefinition.TypeMultimedia),
				enterListingInfo.AddrCountryIdRegion,
				enterListingInfo.AddrCityIdRegion,
				enterListingInfo.AddrStateIdRegion,
				enterListingInfo.AddrZipIdRegion,
				enterListingInfo.AddrNeighborhoodIdRegion,
				enterListingInfo.AddrStateAbbr,
			});

		public async Task<EnterListingInfo> GetEnterListingByIdListingAsync(string idListing)
			=> await GetEnterListingAsync("usp_CRM_GetEnterListingsByIdListing", new { IdListing = idListing });

		private async Task<EnterListingInfo> GetEnterListingAsync(string sql, object parameters)
		{
			EnterListingInfo result;

			using (var connection = new SqlConnection(SqlConfigurationProvider.ConnectionString))
			{
				connection.StatisticsEnabled = true;
				await connection.OpenAsync();

				try
				{
					using (var resultSets = await connection.QueryMultipleAsync(sql, parameters, null, SqlConfigurationProvider.SqlTimeout, CommandType.StoredProcedure))
					{
						result = (await resultSets.ReadAsync<EnterListingInfo>()).FirstOrDefault();
						if (result != null)
						{
							result.EnterListingsAgents = (await resultSets.ReadAsync<EnterListingsAgentInfo>()).ToList();
							result.EnterListingsOpenHouses = (await resultSets.ReadAsync<EnterListingsOpenHouseInfo>()).ToList();
							result.EnterListingsMultimedia = (await resultSets.ReadAsync<TypeMultimediaInfo>()).ToList();
						}
					}
				}
				catch (Exception ex)
				{
					throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters), ex);
				}

				ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(
					sql, parameters, connection.RetrieveStatistics())));
			}

			return result;
		}

		public async Task<IEnumerable<AmenitiesCategoryInfo>> GetAmenitiesCategoryAsync()
			=> await QueryAsync<AmenitiesCategoryInfo>("usp_Configuration_GetEL_Amenities_Category");

		public async Task<IEnumerable<AmenitiesInfo>> GetAmenitiesAsync(string idListing)
			=> await QueryAsync<AmenitiesInfo>("usp_CRM_GetEnterListings_Amenities", new { IdListing = idListing });

		public async Task<bool> CheckEnterListingIsAvailableInCRMAsync(string idListing)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_EnterListings_IsAvailable", new { idListing });

		public async Task<IEnumerable<RepresentationInfo>> GetRepresentationAsync()
			=> await QueryAsync<RepresentationInfo>("usp_Configuration_GetEL_Representation");

		public async Task<Tuple<string, int>> GetEnterListingsByStatusAsync(int idAppUserContext, int from, int to, string searchVal, string searchKey, string orderBy, bool orderAscending, int listingStatus)
		{
			var resultSets = await QueryMultipleAsync<string, int>("usp_CRM_GetEnterListingsByIdListingStatus", new
			{
				IdAppUserContext = idAppUserContext,
				RecordsFrom = from,
				RecordsTo = to,
				SearchKey = searchKey,
				SearchValue = searchVal,
				OrderBy = orderBy,
				OrderAscending = orderAscending,
				IdListingStatus = listingStatus
			});
			return new Tuple<string, int>(resultSets.Item1.FirstOrDefault(), resultSets.Item2.FirstOrDefault());
		}

		public async Task<int> DeleteInactiveListingAsync(string idListing)
			=> await ExecuteAsync("usp_CRM_DeleteInactiveEnterListing", new { IdListing = idListing });

		public async Task<IEnumerable<EnterListingQuickSearchInfo>> GetEnterListingsQuickSearchAsync(int idAppUserContext, string searchTerm, int listingStatus)
			=> await QueryAsync<EnterListingQuickSearchInfo>("usp_CRM_GetEnterListingBySearchTerm", new
			{
				IdAppUserContext = idAppUserContext,
				SearchTerm = searchTerm,
				IdListingStatus = listingStatus
			});

		public async Task<bool> CheckMLSIdExistsInDBAsync(int idAppUserContext, string idMLS)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_EnterListings_CheckIfMLSIdIsAvailable", new
			{
				IdAppUserContext = idAppUserContext,
				IdMLS = idMLS
			});

		public async Task<RecentlyEnteredLocationInfo> GetRecentlyEnteredLocationByUserAsync(int idAppUserContext)
			=> await QueryFirstOrDefaultAsync<RecentlyEnteredLocationInfo>("usp_CRM_EnterListing_GetUserRecentlyEnteredLocation", new
				{
					IdAppUserContext = idAppUserContext
				});

		public async Task<IEnumerable<pw.ListingInfo>> GetEnterListingsForPWMAsync(int idAppUserContext, string searchTerm)
			=> await QueryAsync<pw.ListingInfo>("usp_CRM_GetManualActiveEnterlistingsByIdAppuserContext", new
			{
				IdAppUserContext = idAppUserContext,
				SearchTerm = searchTerm
			});
	}
}
