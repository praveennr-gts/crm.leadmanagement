using System;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class ListingDate : SalesDateBase
    {
        [JsonProperty("soldOrRented")]
        public DateTime? SoldOrRented { get; set; }
    }
}