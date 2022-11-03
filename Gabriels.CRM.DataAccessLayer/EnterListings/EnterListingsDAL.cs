using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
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
        public async Task<int> SaveEnterListingAsync(EnterListingInfo enterListingInfo)
        {
            return await ExecuteAsync("usp_CRM_SaveEnterListings", new
            {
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
                SqFootAveragePrice = enterListingInfo.SqFootAveragePrice,
                LotAcreage = enterListingInfo.LotAcreage,
                LotSize = enterListingInfo.LotSize,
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
            });
        }

        public async Task<EnterListingInfo> GetEnterListingByIdListingAsync(string idListing)
        {
            return await QueryFirstOrDefaultAsync<EnterListingInfo>("usp_CRM_GetEnterListingsTest",
                new { IdListing = idListing });
        }
    }
}
