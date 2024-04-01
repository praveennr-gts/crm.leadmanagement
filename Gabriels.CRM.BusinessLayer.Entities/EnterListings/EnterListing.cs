using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class EnterListing : ListingES, IBusinessEntity
    {
        public int IdAccountGroup { get; set; }
        public int IdAccount { get; set; }        
        public int IdListingType { get; set; }
        public int IdListingStatus { get; set; }
        public int IdPropertyType { get; set; }        
        public string ListedPrice { get; set; }
        public string SoldPrice { get; set; }
        public string SoldDate { get; set; }
        public decimal SqMeterLotSize { get; set; }
        public decimal RoomsTotal { get; set; }
        public string SchoolDistrictId { get; set; }
        public string SchoolElementary { get; set; }
        public string SchoolHigh { get; set; }
        public string SchoolMiddle { get; set; }
        public int IdFinancialTimePeriod { get; set; }
        public int ProcessStatus { get; set; }
        public string ProcessStatusName { get; set; }
        public List<EnterListingsAgent> EnterListingsAgents { get; set; }
        public List<EnterListingsOpenHouse> EnterListingsOpenHouses { get; set; }
        public string IdAmenities { get; set; }
        public List<EnterListingsMultimedia> EnterListingsMultimedia { get; set; }        
        public int IdLanguage { get; set; }        
        public string AddrCountryIdRegion { get; set; }
        public string AddrCityIdRegion { get; set; }
        public string AddrStateIdRegion { get; set; }
        public string AddrZipIdRegion { get; set; }
        public string AddrNeighborhoodIdRegion { get; set; }
        public string AccountName { get; set; }
        public int SqFeetInterior { get; set; }
    }
}
