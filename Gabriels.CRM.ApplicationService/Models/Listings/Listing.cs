using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using System.Collections.Generic;

namespace Gabriels.CRM.ApplicationService.Models.Listings
{
	public class Listing : ListingES
	{
		public string AgentDesignation { get; set; }

		public string AgentFax { get; set; }

		public string AgentProfile { get; set; }

		public string AgentTitle { get; set; }

		public bool AllowUpdate { get; set; }

		public string ContactEmail { get; set; }

		public string ContactName { get; set; }

		public string ContactPhone { get; set; }

		public List<ListingAgent> ContactListingAgentInfo { get; set; }

		public string ContactTitle { get; set; }

		public string DecodeLifeStyle { get; set; }

		public string FacebookUrl { get; set; }

		public string InstagramUrl { get; set; }

		public string LandTenure { get; set; }

		public string LinkedInUrl { get; set; }

		public string ListingAreaDescription { get; set; }

		public string NoOfParkingPlaces { get; set; }

		public new string Photos { get; set; }

		public new string PhotosUrlEncoded { get; set; }

		public List<ListingEnhancedMedia> PhotosEnhanced { get; set; }

		public new string Price { get; set; }
		
		public string PricePer { get; set; }
		
		public string PrimaryAgentProfile { get; set; }

		public string PrimaryContactTitle { get; set; }

		public new string RealEstateTaxAnnual { get; set; }

		public new string RealEstateTaxMonthly { get; set; }

		public string Refreshments { get; set; }

		public string SearchLastUpdate { get; set; }

		public string TemplateHeaderLogo { get; set; }

		public string TwitterUrl { get; set; }
	}
}