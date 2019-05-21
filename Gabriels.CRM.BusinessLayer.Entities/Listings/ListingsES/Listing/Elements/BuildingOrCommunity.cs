using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class BuildingOrCommunity
    {
        public string Id { get; set; }

        public MultiLanguageField Name { get; set; }

        public string BuilderName { get; set; }

        public string Floors { get; set; }

        public string Units { get; set; }

        public string UnitId { get; set; }
    }
}