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
    }
}
