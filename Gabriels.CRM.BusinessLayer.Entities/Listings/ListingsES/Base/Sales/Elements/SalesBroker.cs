using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class SalesBroker
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public Parent Parent { get; set; }

        public SalesBrokerContact Contact { get; set; }
    }
}