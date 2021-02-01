using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class SalesPipeline : IBusinessEntity
	{
		public decimal TotalAmountOfBuyersBudgets { get; set; }
		public int TotalRepresentedBuyers { get; set; }
		public decimal TotalAmountOfSellersHomePrices { get; set; }
		public int TotalSellersWithListings { get; set; }
		public int TotalRepresentedSellersListings { get; set; }
		public decimal TotalAmountOfSellersPocketListingPrices { get; set; }
		public int TotalRepresentedSellersPocketListings { get; set; }
		public decimal TotalAmountOfPendingHomeSalesForBuyers { get; set; }
		public int TotalPendingSalesForBuyers { get; set; }
		public decimal TotalAmountOfPendingHomeSalesForSellers { get; set; }
		public int TotalPendingSalesForSellers { get; set; }
		public decimal TotalAmountOfClosedHomeSalesForBuyers { get; set; }
		public int TotalClosedListingsForBuyers { get; set; }
		public decimal TotalAmountOfClosedHomeSalesForSellers { get; set; }
		public int TotalClosedListingsForSellers { get; set; }
		public decimal Commission { get; set; }
	}
}