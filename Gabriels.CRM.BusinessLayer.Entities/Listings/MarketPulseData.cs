
namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
    public class MarketPulseData
    {
        public int BuyerNeeds { get; set; }
        public int PocketListings { get; set; }
        public int ComingSoon { get; set; }
        public int ActiveListings { get; set; }
        public int PendingSales { get; set; }
        public int ClosedSales { get; set; }
        public int AverageTimeOnMarket { get; set; }
        public decimal AverageSoldPrice { get; set; }
		public decimal AveragePricePerSquareFoot { get; set; }
		public int BrokerListings { get; set; }
	}
}




