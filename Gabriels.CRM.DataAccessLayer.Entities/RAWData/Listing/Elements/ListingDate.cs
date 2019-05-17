using System;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class ListingDate : SalesDateBase
    {
        [JsonProperty("soldOrRented")]
        public DateTime SoldOrRented { get; set; }
    }
}