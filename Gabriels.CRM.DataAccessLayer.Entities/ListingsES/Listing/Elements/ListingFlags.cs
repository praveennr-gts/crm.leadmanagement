using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class ListingFlags : FlagsBase
    {
        [JsonProperty("hideAddress")]
        public bool HideAddress { get; set; }

        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("status")]
        public string[] Status { get; set; }

        [JsonProperty("requiresRegistration")]
        public bool RequiresRegistration { get; set; }

        [JsonProperty("priceChanged")]
        public bool PriceChanged { get; set; }

        public bool DemographicsEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.Demographics);
        }

        public bool EducationEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.Education);
        }
        public bool MarketDataEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.MarketData);
        }

        public bool MarketTrendsEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.MarketTrends);
        }

        public bool PrintBrochureEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.PrintBrochure);
        }

        public bool VodEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.Vod);
        }

        public bool CmlEnabled()
        {
            return Include.Contains(ListingIncludeFlagKeys.Cml);
        }

        public bool IsFeatured()
        {
            return Include.Contains(StatusFlagKeys.Featured);
        }

        public bool IsNew()
        {
            return Include.Contains(StatusFlagKeys.New);
        }

        public bool IsPriceReduced()
        {
            return Include.Contains(StatusFlagKeys.PriceReduced);
        }

        public bool IsOpenHouse()
        {
            return Include.Contains(StatusFlagKeys.OpenHouse);
        }

        public bool IsContractPending()
        {
            return Include.Contains(StatusFlagKeys.ContractPending);
        }

        public bool IsUnderContract()
        {
            return Include.Contains(StatusFlagKeys.UnderContract);
        }

        public ListingFlags()
        {
            Include = new string[0];
            Status = new string[0];
        }
    }
}