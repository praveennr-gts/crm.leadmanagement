using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
    public class ListingQuickSearch
    {        
        public string AddrCity { get; set; }

        public string AddrStateAbbr { get; set; }

        public string Address { get; set; }

        public string AddrZip { get; set; }

        public string AddressDisplay { get; set; }

        public string AddrCountry { get; set; }

        public string IdListing { get; set; }

        public string IdMLS { get; set; }

        public string IdWeb { get; set; }
       
        public string Price { get; set; } 

        public string PropertyThumbnailEncoded { get; set; }
    }
}
