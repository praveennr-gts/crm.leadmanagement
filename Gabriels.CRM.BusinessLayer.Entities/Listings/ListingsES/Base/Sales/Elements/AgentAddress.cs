using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class AgentAddress
    {
        public string Id { get; set; }

        public AgentAddressRegions Regions { get; set; }

        public string Zip { get; set; }

        public string Street { get; set; }

        public MultiLanguageField City { get; set; }

        public MultiLanguageField State { get; set; }

        public MultiLanguageField Country { get; set; }
    }
}