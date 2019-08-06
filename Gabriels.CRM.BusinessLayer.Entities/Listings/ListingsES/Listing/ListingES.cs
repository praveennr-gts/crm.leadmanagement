using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing
{
	public class ListingES
	{
		public string AddrCity { get; set; }

		public string AddrCountry { get; set; }

		public string AddrDisplay { get; set; }

		public string AddrState { get; set; }

		public string AddrStateAbbr { get; set; }

		public string AddrZip { get; set; }

		public string Address { get; set; }

		public string AddressDisplay { get; set; }

		public string AddressFormatted { get; set; }

		public string AdvertiserName { get; set; }

		public string AgentDesignation { get; set; }

		public string AgentDirectoryEmail { get; set; }

		public string AgentDirectoryEmails { get; set; }

		public string AgentDirectoryName { get; set; }

		public string AgentDirectoryNames { get; set; }

		public string AgentFax { get; set; }

		public string AgentProfile { get; set; }

		public string AgentTitle { get; set; }

		public string BathsCombined { get; set; }

		public string BathsFull { get; set; }

		public string BathsPartial { get; set; }

		public string Bedroom { get; set; }

		public string BuiltYear { get; set; }

		public string Category { get; set; }

		public string Channel { get; set; }

		public int CodeMarketStatus { get; set; }

		public string CommentsAlternative { get; set; }

		public string CommentsAlternativeShort { get; set; }

		public string CommentsLong { get; set; }

		public string CommentsShort { get; set; }

		public string ContactEmails { get; set; }

		public string ContactTitle { get; set; }

		public List<ListingAgent> ContactListingAgentInfo { get; set; }

		public string ContactPhotos { get; set; }

		[ScriptIgnore]
		public DateTime DateAdded { get; set; }

		public string DateNewGTS { get; set; }

		[ScriptIgnore]
		public DateTime DateLastUpdated { get; set; }

		public string DateNewSource { get; set; }

		public int DaysOnMarket { get; set; }

		public string DecodeListingDescriptionType { get; set; }

		public string DecodeMarketStatus { get; set; }

		public string DecodeParking { get; set; }

		public string DecodePropertyType { get; set; }

		public string[] DripMarketingCampaigns { get; set; }

		public string ExpirationDate { get; set; }

		public bool Expired { get; set; }

		public string FacebookUrl { get; set; }

		[ScriptIgnore]
		public List<KeyValuePair<int, string>> Floorplans { get; set; }

		public string GeoLatLng { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string IdActiveListing { get; set; }

		public string IdAgents { get; set; }

		public string IdBroker { get; set; }

		public string IdListing { get; set; }

		public string IdMLS { get; set; }

		public string IdWeb { get; set; }

		public string Inclusions { get; set; }

		public string InstagramUrl { get; set; }

		public bool IsBrokerListing { get; set; }

		public string LandTenure { get; set; }

		public string LinkedInUrl { get; set; }

		public string ListingAreaDescription { get; set; }

		public string LotSizeDisplay { get; set; }

		public string MonthlyCCMaintenance { get; set; }

		public double MonthlyCCMaintenanceUnformatted { get; set; }

		public string NameCountryISO3 { get; set; }

		public string Neighborhood { get; set; }

		public string NoOfParkingPlaces { get; set; }

		public string[] OpenHouse { get; set; }

		[ScriptIgnore]
		public DateTime[] OpenHousesFrom { get; set; }

		[ScriptIgnore]
		public DateTime[] OpenHousesTo { get; set; }

		public string OpenHouseDate { get; set; }

		public string OpenHouseDate2 { get; set; }

		public string OpenHouseDate3 { get; set; }

		public string OpenHouseDate4 { get; set; }

		public string OpenHouseTime { get; set; }

		public string OpenHouseTime2 { get; set; }

		public string OpenHouseTime3 { get; set; }

		public string OpenHouseTime4 { get; set; }

		public List<KeyValuePair<int, string>> Photos { get; set; }

		public List<KeyValuePair<int, string>> PhotosUrlEncoded { get; set; }

		public string PostedDaysAgo { get; set; }

		public string Price { get; set; }

		[ScriptIgnore]
		public double PriceLocal { get; set; }

		public string PriceLocalFormatted { get; set; }

		[ScriptIgnore]
		public string PriceLocalCurrency { get; set; }

		public double PriceUnformatted { get; set; }

		public string PrimaryAgentProfile { get; set; }

		public string PrimaryContactEmail { get; set; }

		public string PrimaryContactName { get; set; }

		public string PrimaryContactPhoto { get; set; }

		public string PrimaryContactPhone { get; set; }

		public string PrimaryContactTitle { get; set; }

		public string PropertyThumbnail { get; set; }

		public string PropertyThumbnailEncoded { get; set; }

		public string PropertyWebsiteURL { get; set; }

		public string RealEstateTaxAnnual { get; set; }

		public double RealEstateTaxAnnualUnformatted { get; set; }

		public string RealEstateTaxMonthly { get; set; }

		public double RealEstateTaxMonthlyUnformatted { get; set; }

		public string RecordType { get; set; }

		public string Refreshments { get; set; }

		public string SearchLastUpdate { get; set; }

		public string SeoURL { get; set; }

		public object SiteSettings { get; set; }

		public string SqFeetInteriorDisplay { get; set; }

		public string Subdivision { get; set; }

		public string TemplateHeaderLogo { get; set; }

		public string TwitterUrl { get; set; }

		public string VideoTour { get; set; }

		public string VirtualTour { get; set; }

		public string ZipCode { get; set; }
	}
}