using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.MarketingRequest
{
	public interface IListingMarketingRequestBL
	{
		Task<Entities.Listings.MarketingRequest> GetListingMarketingRequestAsync(string idListing);
		Task<bool> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments);
		Task<string> GetListingRawDataByIdAsync(string idListing);
	}
}
