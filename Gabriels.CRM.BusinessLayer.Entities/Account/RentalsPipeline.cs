using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class RentalsPipeline : IBusinessEntity
	{
		public decimal TotalAmountOfRentersBudgets { get; set; }
		public int TotalRepresentedRenters { get; set; }
		public decimal TotalAmountOfLandlordsHomePrices { get; set; }
		public int TotalLandlordsWithListings { get; set; }
		public int TotalRepresentedLandlordsListings { get; set; }
		public decimal TotalAmountOfLandlordsPocketListingPrices { get; set; }
		public int TotalRepresentedLandlordsPocketListings { get; set; }
		public decimal TotalAmountOfPendingHomeSalesForRenters { get; set; }
		public int TotalPendingSalesForRenters { get; set; }
		public decimal TotalAmountOfPendingHomeSalesForLandlords { get; set; }
		public int TotalPendingSalesForLandlords { get; set; }
		public decimal TotalAmountOfClosedHomeSalesForRenters { get; set; }
		public int TotalClosedListingsForRenters { get; set; }
		public decimal TotalAmountOfClosedHomeSalesForLandlords { get; set; }
		public int TotalClosedListingsForLandlords { get; set; }
		public decimal Commission { get; set; }
	}
}