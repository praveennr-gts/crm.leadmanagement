using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class Schools
    {
        public District District { get; set; }

        public Parent Elementary { get; set; }

        public Parent Middle { get; set; }

        public Parent High { get; set; }
    }
}