using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesFeaturesBase
    {
        [JsonProperty("additionalListingTypes")]
        public string[] AdditionalListingTypes { get; set; }

        [JsonProperty("amenityFeatures")]
        public string[] AmenityFeatures { get; set; }

        [JsonProperty("basementTypes")]
        public string[] BasementTypes { get; set; }

        [JsonProperty("builtYear")]
        public int BuiltYear { get; set; }

        [JsonProperty("communityAmenities")]
        public string[] CommunityAmenities { get; set; }

        [JsonProperty("communityFeatures")]
        public string[] CommunityFeatures { get; set; }

        [JsonProperty("constructionTypes")]
        public string[] ConstructionTypes { get; set; }

        [JsonProperty("coolingTypes")]
        public string[] CoolingTypes { get; set; }

        [JsonProperty("financeOptions")]
        public string[] FinanceOptions { get; set; }

        [JsonProperty("inclusions")]
        public string[] Inclusions { get; set; }
		
        [JsonProperty("descriptionTypes")]
        public string[] DescriptionTypes { get; set; }

        [JsonProperty("locationAmenities")]
        public string[] LocationAmenities { get; set; }

        [JsonProperty("locationViewTypes")]
        public string[] LocationViewTypes { get; set; }

        [JsonProperty("lotFeatures")]
        public string[] LotFeatures { get; set; }

        [JsonProperty("parkingTypes")]
        public string[] ParkingTypes { get; set; }

        [JsonProperty("petPolicies")]
        public string[] PetPolicies { get; set; }

        [JsonProperty("popularFeatures")]
        public string[] PopularFeatures { get; set; }

        [JsonProperty("propertyType")]
        public string PropertyType { get; set; }

        [JsonProperty("stories")]
        public uint Stories { get; set; }

        [JsonProperty("styles")]
        public string[] Styles { get; set; }

        [JsonProperty("utilities")]
        public string[] Utilities { get; set; }

		[Nested]
        [JsonProperty("catchAll")]
        public CatchAll[] CatchAll { get; set; }
    }
}