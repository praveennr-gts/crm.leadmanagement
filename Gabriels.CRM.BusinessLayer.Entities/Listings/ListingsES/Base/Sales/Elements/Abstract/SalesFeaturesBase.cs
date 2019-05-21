using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesFeaturesBase
    {
        public string[] AdditionalListingTypes { get; set; }

        public string[] AmenityFeatures { get; set; }

        public string[] BasementTypes { get; set; }

        public int BuiltYear { get; set; }

        public string[] CommunityAmenities { get; set; }

        public string[] CommunityFeatures { get; set; }

        public string[] ConstructionTypes { get; set; }

        public string[] CoolingTypes { get; set; }

        public string[] FinanceOptions { get; set; }

        public string[] Inclusions { get; set; }
		
        public string[] DescriptionTypes { get; set; }

        public string[] LocationAmenities { get; set; }

        public string[] LocationViewTypes { get; set; }

        public string[] LotFeatures { get; set; }

        public string[] ParkingTypes { get; set; }

        public string[] PetPolicies { get; set; }

        public string[] PopularFeatures { get; set; }

        public string PropertyType { get; set; }

        public uint Stories { get; set; }

        public string[] Styles { get; set; }

        public string[] Utilities { get; set; }

        public CatchAll[] CatchAll { get; set; }
    }
}