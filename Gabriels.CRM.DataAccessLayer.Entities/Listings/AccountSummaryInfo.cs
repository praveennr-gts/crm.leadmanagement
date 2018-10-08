using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class AccountSummaryInfo : IEntity
	{
		public int? NumberOfSalesInquiries { get; set; }
		public int? NumberOfSavedSalesListings { get; set; }
		public decimal? MinPriceForSalesSavedListings { get; set; }
		public decimal? MaxPriceForSalesSavedListings { get; set; }
		public decimal? MinPriceForRentalSavedListings { get; set; }
		public decimal? MaxPriceForRentalSavedListings { get; set; }
		public int? NumberOfSavedSalesSearches { get; set; }
		public int? NumberOfRentalInquiries { get; set; }
		public int? NumberOfSavedRentalListings { get; set; }
		public int? NumberOfSavedRentalSearches { get; set; }
		public string MostRecentLogin { get; set; }
	   
	}
}