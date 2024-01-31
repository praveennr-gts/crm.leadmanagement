using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for EnterListingsHandler
    /// </summary>
    public class EnterListingsHandler : AjaxHandler
    {
        private const string GetEnterListingOptions = "GetEnterListingOptions";
        private const string SaveEnterListing = "SaveEnterListing";
        private const string GetEnterListingById = "GetEnterListingById";
        private const string GetAmenities = "GetAmenities";
        private const string GetInActiveListings = "GetInActiveListings";
        private const string DeleteInactiveListing = "DeleteInactiveListing";
        private const string CheckIfMLSIdIsAvailable = "CheckIfMLSIdIsAvailable";

        public IEnterListingsBL EnterListingsBL { get; set; }
        public IAdminToolBL AdminToolBL { get; set; }
        public IListingsBL ListingsBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {

            switch (action)
            {
                case GetEnterListingOptions:
                    {
                        var listingTypes = await EnterListingsBL.GetListingTypesAsync();
                        var listingStatuses = await EnterListingsBL.GetListingStatusAsync();
                        var listingPropertyTypes = await EnterListingsBL.GetPropertyTypesAsync();
                        var financialTimePeriods = await EnterListingsBL.GetFinancialTimePeriodsAsync();
                        var openhouseTimes = await EnterListingsBL.GetOpenhouseTimesAsync();
                        var openhouseTypes = await EnterListingsBL.GetOpenhouseTypesAsync();
                        var phoneTypes = await EnterListingsBL.GetPhoneTypesAsync();
                        var languages = await EnterListingsBL.GetLanguagesAsync();
                        var countries = await AdminToolBL.GetCountriesFromAffinityAsync(LeadManagementHelper.AdminAPIUrl);
                        var amenitiesCategories = await EnterListingsBL.GetAmenitiesCategoryAsync();
                        var representations = await EnterListingsBL.GetRepresentationAsync();

                        var enterListingOptions = new EnterListingOptions
                        {
                            ListingTypes = listingTypes,
                            ListingStatuses = listingStatuses,
                            ListingPropertyTypes = listingPropertyTypes,
                            FinancialTimePeriods = financialTimePeriods,
                            OpenhouseTimes = openhouseTimes,
                            OpenhouseTypes = openhouseTypes,
                            PhoneTypes = phoneTypes,
                            Languages = languages,
                            Countries = countries,
                            AmenitiesCategories = amenitiesCategories,
                            Representations = representations
                        };

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new { enterListingOptions }
                        };
                    }

                case SaveEnterListing:
                    {

                        var enterListing = new EnterListing
                        {
                            IdListingType = ActionParameters.GetInt("IdListingType"),
                            IdListingStatus = ActionParameters.GetInt("IdListingStatus"),
                            IdPropertyType = ActionParameters.GetInt("IdPropertyType"),
                            IdListing = ActionParameters.GetString("IdListing"),
                            IdMLS = ActionParameters.GetString("IdMLS"),
                            BuiltYear = ActionParameters.GetString("BuiltYear"),
                            BuildingName = ActionParameters.GetString("BuildingName"),
                            Address = ActionParameters.GetString("Address"),
                            UnitAptId = ActionParameters.GetString("UnitAptId"),
                            AddrDisplay = ActionParameters.GetString("AddrDisplay"),
                            AddrCountry = ActionParameters.GetString("AddrCountry"),
                            AddrState = ActionParameters.GetString("AddrState"),
                            AddrCity = ActionParameters.GetString("AddrCity"),
                            AddrZip = ActionParameters.GetString("AddrZip"),
                            AddrNeighborhood = ActionParameters.GetString("AddrNeighborhood"),
                            Subdivision = ActionParameters.GetString("Subdivision"),
                            Price = ActionParameters.GetString("Price"),
                            RealEstateTaxAnnual = ActionParameters.GetString("RealEstateTaxAnnual"),
                            RealEstateTaxMonthly = ActionParameters.GetString("RealEstateTaxMonthly"),
                            ListedPrice = ActionParameters.GetString("ListedPrice"),
                            SoldPrice = ActionParameters.GetString("SoldPrice"),
                            SoldDate = ActionParameters.GetDateTimeOrNull("SoldDate"),
                            Bedroom = ActionParameters.GetString("Bedroom"),
                            BathsFull = ActionParameters.GetString("BathsFull"),
                            BathsPartial = ActionParameters.GetString("BathsPartial"),
                            SqFootAveragePrice = ActionParameters.GetString("SqFootAveragePrice"),
                            LotAcreage = ActionParameters.GetString("LotAcreage"),
                            LotSize = ActionParameters.GetInt("LotSize"),
                            RoomsTotal = ActionParameters.GetDecimal("RoomsTotal"),
                            AreaDescription = ActionParameters.GetString("AreaDescription"),
                            SchoolDistrictId = ActionParameters.GetString("SchoolDistrictId"),
                            SchoolElementary = ActionParameters.GetString("SchoolElementary"),
                            SchoolHigh = ActionParameters.GetString("SchoolHigh"),
                            SchoolMiddle = ActionParameters.GetString("SchoolMiddle"),
                            IdFinancialTimePeriod = ActionParameters.GetInt("IdFinancialTimePeriod"),
                            ProcessStatus = ActionParameters.GetInt("ProcessStatus"),
                            EnterListingsAgents = (List<EnterListingsAgent>)LeadManagementHelper.Deserialize(
                            ActionParameters.GetString("EnterListingsAgents", "[]"), typeof(List<EnterListingsAgent>)),
                            EnterListingsOpenHouses = (List<EnterListingsOpenHouse>)LeadManagementHelper.Deserialize(
                            ActionParameters.GetString("EnterListingsOpenHouses", "[]"), typeof(List<EnterListingsOpenHouse>)),
                            IdLanguage = ActionParameters.GetInt("IdLanguage"),
                            IdAmenities = ActionParameters.GetString("IdAmenities"),
                            EnterListingsMultimedia = (List<EnterListingsMultimedia>)LeadManagementHelper.Deserialize(ActionParameters.GetString("EnterListingsMultimedia", "[]"),
                                                        typeof(List<EnterListingsMultimedia>)) ?? new List<EnterListingsMultimedia>(),                            
                            AddrCountryIdRegion = ActionParameters.GetString("AddrCountryIdRegion"),
                            AddrCityIdRegion = ActionParameters.GetString("AddrCityIdRegion"),
                            AddrStateIdRegion = ActionParameters.GetString("AddrStateIdRegion"),
                            AddrZipIdRegion = ActionParameters.GetString("AddrZipIdRegion"),
                            AddrNeighborhoodIdRegion = ActionParameters.GetString("AddrNeighborhoodIdRegion")
                        };

                        var status = await EnterListingsBL.SaveEnterListingAsync(enterListing);
                        return new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "EnterListing has been saved" : "Error saving EnterListing"
                        };
                    }

                case GetEnterListingById:
                    {
                        var idListing = ActionParameters.GetString("IdListing");
                        var ListingIsAvailabeInCRM = await EnterListingsBL.CheckEnterListingIsAvailableInCRMAsync(idListing);
                        if (ListingIsAvailabeInCRM)
                        {
                            var listing = await EnterListingsBL.GetEnterListingByIdListingAsync(idListing);

                            return new ProcessActionResult
                            {
                                Status = true,
                                Data = new { listing }
                            };

                        }
                        else
                        {
                            return new ProcessActionResult
                            {
                                Status = false,
                                Message = "No listing found.",
                            };
                        }
                    }

                case GetAmenities:
                    {
                        var amenities = await EnterListingsBL.GetAmenitiesAsync(ActionParameters.GetString("IdListing"));
                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new { amenities }
                        };

                    }

                case GetInActiveListings:
				{
                    var result = await EnterListingsBL.GetInActiveListingsAsync(
                        ActionParameters.GetInt("from"),
                        ActionParameters.GetInt("to"),
                        ActionParameters.GetString("searchval"),
                        ActionParameters.GetString("searchkey"),
                        ActionParameters.GetString("orderBy"),
                        ActionParameters.GetBoolOrNull("orderAscending") ?? false
                        );
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new 
                        { 
                            listings = (List<EnterListing>)LeadManagementHelper.Deserialize(result.Item1 ?? "[]",
                                        typeof(List<EnterListing>)) ?? new List<EnterListing>(),
                            totalInactiveListingCount = result.Item2
                        }
                    };
                }

                case DeleteInactiveListing:
					{
						var status = await EnterListingsBL.DeleteInactiveListingAsync(ActionParameters.GetString("idListing"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "InactiveListing has been deleted" : "Error deleting InactiveListing"
                        };
					}

                case CheckIfMLSIdIsAvailable:
                {
                    var idMLS = ActionParameters.GetString("idMLS")?.ToLowerInvariant().Trim();
                    if (!await EnterListingsBL.CheckIfMLSIdIsAvailableinDBAsync(idMLS))
                    {                        
                        return new ProcessActionResult
						{
							Status = await ListingsBL.CheckIfMLSIdIsAvailableinESAsync(idMLS),
						};
                    }
                    
                    return new ProcessActionResult
                    {
                        Status = true,
                    };
                }

                default:
                    {
                        throw new Exception($"Action implementation is missing for {action}.");
                    }
            }
        }
    }
}