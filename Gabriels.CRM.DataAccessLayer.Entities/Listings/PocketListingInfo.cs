using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class PocketListingInfo : IEntity
    {
        public int IdPocketListing { get; set; }
        public string ListingInfo { get; set; }
        public Dictionary<string, string> SourceListingInfo { get; set; }
        public bool AllowUpdate { get; set; }
        public string IdAgent { get; set; }
        public string IdAccount { get; set; }
        public string IdAccountGroup { get; set; }
        public string IdActiveListing { get; set; }
        public string ZipCode { get; set; }
        public bool Active { get; set; }
    }
}