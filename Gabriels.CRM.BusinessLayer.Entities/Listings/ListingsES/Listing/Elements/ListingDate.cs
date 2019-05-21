using System;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class ListingDate : SalesDateBase
    {
        public DateTime SoldOrRented { get; set; }
    }
}