using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class EnterListingInfo : IEntity
    {
        public int IdAccountGroup { get; set; }
        public int IdAccount { get; set; }
        public int IdListingType { get; set; }
        public int IdListingStatus { get; set; }
        public int IdPropertyType { get; set; }
        public string IdMLS { get; set; }
        public string IdListing { get; set; }
        public string BuiltYear { get; set; }
        public string BuildingName { get; set; }
        public string Address { get; set; }
        public string UnitAptId { get; set; }
        public string AddrDisplay { get; set; }
        public string AddrCountry { get; set; }
        public string AddrCity { get; set; }
        public string AddrState { get; set; }
        public string AddrZip { get; set; }
        public string AddrNeighborhood { get; set; }
        public string Subdivision { get; set; }
        public string Price { get; set; }
        public string RealEstateTaxAnnual { get; set; }
        public string RealEstateTaxMonthly { get; set; }
        public string ListedPrice { get; set; }
        public string SoldPrice { get; set; }
        public DateTime? SoldDate { get; set; }
        public int Bedroom { get; set; }
        public int BathsFull { get; set; }
        public int BathsPartial { get; set; }
        public string SqFootAveragePrice { get; set; }
        public decimal LotAcreage { get; set; }
        public string LotSize { get; set; }
        public decimal RoomsTotal { get; set; }
        public string AreaDescription { get; set; }
        public string SchoolDistrictId { get; set; }
        public string SchoolElementary { get; set; }
        public string SchoolHigh { get; set; }
        public string SchoolMiddle { get; set; }
        public int IdFinancialTimePeriod { get; set; }
        public int ProcessStatus { get; set; }
        public DateTime? DateCreated { get; set; }
        public List<EnterListingsAgentInfo> EnterListingsAgents { get; set; }
        public List<EnterListingsOpenHouseInfo> EnterListingsOpenHouses { get; set; }
        public string IdAmenities { get; set; }
        public IEnumerable<TypeMultimediaInfo> EnterListingsMultimedia { get; set; }
        public int IdLanguage { get; set; }
        public int IdRepresentation { get; set; }
        public string AddrCountryIdRegion { get; set; }
        public string AddrCityIdRegion { get; set; }
        public string AddrStateIdRegion { get; set; }
        public string AddrZipIdRegion { get; set; }
        public string AddrNeighborhoodIdRegion { get; set; }
        public string PropertyTypeName { get; set; }
        public string ListingStatusName { get; set; }
        public string SellerName { get; set; }
    }
}
