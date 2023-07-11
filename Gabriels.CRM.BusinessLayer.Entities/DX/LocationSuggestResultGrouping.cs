using Gabriels.CRM.BusinessLayer.Entities.Listings;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.DX
{
    public class LocationSuggestResultGrouping
    {
        public IEnumerable<LocationSuggestResult> Neighborhoods { get; set; }
        public IEnumerable<LocationSuggestResult> Cities { get; set; }
        public IEnumerable<LocationSuggestResult> States { get; set; }
        public IEnumerable<LocationSuggestResult> Counties { get; set; }
        public IEnumerable<LocationSuggestResult> Regions { get; set; }
        public IEnumerable<LocationSuggestResult> Zipcode { get; set; }
        public IEnumerable<ListingQuickSearch> Address { get; set; }
        public IEnumerable<ListingQuickSearch> ListingID { get; set; }
    }
}
