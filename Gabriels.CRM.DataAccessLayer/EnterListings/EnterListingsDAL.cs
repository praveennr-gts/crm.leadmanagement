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

namespace Gabriels.CRM.DataAccessLayer.EnterListings
{
    class EnterListingsDAL : BaseDataAccessLayer, IEnterListingsDAL
    {
        public EnterListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<IEnumerable<ListingTypeInfo>> GetListingTypesAsync()
        {
            return await QueryAsync<ListingTypeInfo>("usp_Configuration_GetEL_ListingType");
        }
        public async Task<IEnumerable<ListingStatusInfo>> GetListingStatusAsync()
        {
            return await QueryAsync<ListingStatusInfo>("usp_Configuration_GetEL_ListingStatus");
        }
        public async Task<IEnumerable<ListingPropertyTypeInfo>> GetPropertyTypesAsync()
        {
            return await QueryAsync<ListingPropertyTypeInfo>("usp_Configuration_GetEL_PropertyType");
        }

        public async Task<IEnumerable<FinancialTimePeriodInfo>> GetFinancialTimePeriodsAsync()
        {
            return await QueryAsync<FinancialTimePeriodInfo>("usp_Configuration_GetEL_FinancialTimePeriod");
        }
        public async Task<IEnumerable<OpenhouseTimeInfo>> GetOpenhouseTimesAsync()
        {
            return await QueryAsync<OpenhouseTimeInfo>("usp_Configuration_GetEL_OpenhouseTime");
        }
        public async Task<IEnumerable<OpenhouseTypeInfo>> GetOpenhouseTypesAsync()
        {
            return await QueryAsync<OpenhouseTypeInfo>("usp_Configuration_GetEL_OpenhouseType");
        }
        public async Task<IEnumerable<PhoneTypeInfo>> GetPhoneTypesAsync()
        {
            return await QueryAsync<PhoneTypeInfo>("usp_Configuration_GetEL_PhoneType");
        }

        public async Task<IEnumerable<LanguageInfo>> GetLanguagesAsync()
        {
            return await QueryAsync<LanguageInfo>("usp_Configuration_GetEL_Languages");
        }
        public async Task<int> SaveEnterListingAsync(EnterListingInfo enterListingInfo, int idAppuserContext)
        {
            return await ExecuteAsync("usp_CRM_SaveEnterListings", new
            {
                IdAppuserContext = idAppuserContext,
                IdAccount = enterListingInfo.IdAccount,
                IdAccountGroup = enterListingInfo.IdAccountGroup,
                IdListingType = enterListingInfo.IdListingType,
                IdListingStatus = enterListingInfo.IdListingStatus,
                IdPropertyType = enterListingInfo.IdPropertyType,
                IdListing = enterListingInfo.IdListing,
                IdMLS = enterListingInfo.IdMLS,
                BuiltYear = enterListingInfo.BuiltYear,
                BuildingName = enterListingInfo.BuildingName,
                Address = enterListingInfo.Address,
                UnitAptId = enterListingInfo.UnitAptId,
                AddrDisplay = enterListingInfo.AddrDisplay,
                AddrCountry = enterListingInfo.AddrCountry,
                AddrCity = enterListingInfo.AddrCity,
                AddrState = enterListingInfo.AddrState,
                AddrZip = enterListingInfo.AddrZip,
                AddrNeighborhood = enterListingInfo.AddrNeighborhood,
                Subdivision = enterListingInfo.Subdivision,
                Price = enterListingInfo.Price,
                RealEstateTaxAnnual = enterListingInfo.RealEstateTaxAnnual,
                RealEstateTaxMonthly = enterListingInfo.RealEstateTaxMonthly,
                ListedPrice = enterListingInfo.ListedPrice,
                SoldPrice = enterListingInfo.SoldPrice,
                SoldDate = enterListingInfo.SoldDate,
                Bedroom = enterListingInfo.Bedroom,
                BathsFull = enterListingInfo.BathsFull,
                BathsPartial = enterListingInfo.BathsPartial,
                SqFeetInterior = enterListingInfo.SqFeetInterior,
                LotAcreage = enterListingInfo.LotAcreage,
                SqMeterLotSize = enterListingInfo.SqMeterLotSize,
                RoomsTotal = enterListingInfo.RoomsTotal,
                AreaDescription = enterListingInfo.AreaDescription,
                SchoolDistrictId = enterListingInfo.SchoolDistrictId,
                SchoolElementary = enterListingInfo.SchoolElementary,
                SchoolHigh = enterListingInfo.SchoolHigh,
                SchoolMiddle = enterListingInfo.SchoolMiddle,
                IdFinancialTimePeriod = enterListingInfo.IdFinancialTimePeriod,
                ProcessStatus = enterListingInfo.ProcessStatus,
                DateCreated = enterListingInfo.DateCreated,
                EnterListingsAgents = (enterListingInfo.EnterListingsAgents ?? new List<EnterListingsAgentInfo>()).AsTableValuedParameter(
                        TVPType.EnterListingsAgents, TVPColumnDefinition.EnterListingsAgents),
                EnterListingsOpenHouses = (enterListingInfo.EnterListingsOpenHouses ?? new List<EnterListingsOpenHouseInfo>()).AsTableValuedParameter(
                        TVPType.EnterListingsOpenHouses, TVPColumnDefinition.EnterListingsOpenHouses),
                IdLanguage = enterListingInfo.IdLanguage,
                IdAmenities = enterListingInfo.IdAmenities,
                EnterListingsMultimedia = (enterListingInfo.EnterListingsMultimedia ?? new List<TypeMultimediaInfo>()).AsTableValuedParameter(TVPType.EnterListingsMultimedia,
                    TVPColumnDefinition.TypeMultimedia),                
                AddrCountryIdRegion = enterListingInfo.AddrCountryIdRegion,
                AddrCityIdRegion = enterListingInfo.AddrCityIdRegion,
                AddrStateIdRegion = enterListingInfo.AddrStateIdRegion,
                AddrZipIdRegion = enterListingInfo.AddrZipIdRegion,
                AddrNeighborhoodIdRegion = enterListingInfo.AddrNeighborhoodIdRegion,
                AddrStateAbbr = enterListingInfo.AddrStateAbbr,
            });
        }

        public async Task<EnterListingInfo> GetEnterListingByIdListingAsync(string idListing)
        {
            return await GetEnterListingAsync("usp_CRM_GetEnterListingsByIdListing",
                new { IdListing = idListing });
        }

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

                ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(sql, parameters, connection.RetrieveStatistics())));
            }

            return result;
        }

        public async Task<IEnumerable<AmenitiesCategoryInfo>> GetAmenitiesCategoryAsync()
        {
            return await QueryAsync<AmenitiesCategoryInfo>("usp_Configuration_GetEL_Amenities_Category");
        }

        public async Task<IEnumerable<AmenitiesInfo>> GetAmenitiesAsync(string idListing)
        {
            return await QueryAsync<AmenitiesInfo>("usp_CRM_GetEnterListings_Amenities",
                new { IdListing = idListing });
        }

        public async Task<bool> CheckEnterListingIsAvailableInCRMAsync(string idListing)
        {
            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_EnterListings_IsAvailable", new { idListing });
        }
        public async Task<IEnumerable<RepresentationInfo>> GetRepresentationAsync()
        {
            return await QueryAsync<RepresentationInfo>("usp_Configuration_GetEL_Representation");
        }

		public async Task<Tuple<string, int>> GetEnterListingsByStatusAsync(int idAppUserContext, int from, int to, string searchVal, string searchKey, string orderBy, bool orderAscending, int listingStatus)
        {
            var resultSets = await QueryMultipleAsync<string, int>("usp_CRM_GetEnterListingsByIdListingStatus",
                new { 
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
        {
            return await ExecuteAsync("usp_CRM_DeleteInactiveEnterListing", new { IdListing = idListing });
        }

        public async Task<IEnumerable<EnterListingQuickSearchInfo>> GetEnterListingsQuickSearchAsync(int idAppUserContext, string searchTerm, int listingStatus)
        {
            return await QueryAsync<EnterListingQuickSearchInfo>("usp_CRM_GetEnterListingBySearchTerm", new
            {
                IdAppUserContext = idAppUserContext,
                SearchTerm = searchTerm,
                IdListingStatus = listingStatus
            });
        }

        public async Task<bool> CheckMLSIdExistsInDBAsync(int idAppUserContext, string idMLS)
        {
            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_EnterListings_CheckIfMLSIdIsAvailable", new 
            { 
                IdAppUserContext = idAppUserContext,
                IdMLS = idMLS
            });
        }

        public async Task<RecentlyEnteredLocationInfo> GetRecentlyEnteredLocationByUserAsync(int idAppUserContext)
        {
            return await QueryFirstOrDefaultAsync<RecentlyEnteredLocationInfo>("usp_CRM_EnterListing_GetUserRecentlyEnteredLocation", new
            {
                IdAppUserContext = idAppUserContext
            });
        }
    }
}
